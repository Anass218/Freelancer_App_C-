using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Khin_Zaw_Oo_ADI.Classes
{
    internal abstract class User
    {
        private const string PasswordRegexPattern = @"^(?=.*[a-z])(?=.*[A-Z]).{8,12}$";
        private static readonly Regex PasswordValidator = new Regex(PasswordRegexPattern, RegexOptions.Compiled);

        private readonly DatabaseConnection _dbConnection = new DatabaseConnection();
        private string _tableName => Program.status.Equals("Freelancer", StringComparison.OrdinalIgnoreCase)
            ? "freelancer"
            : "client";

        public string Username { get; set; }
        public string Password { get; set; }

        public bool Login() => ExecuteAuthenticationQuery(
            $"SELECT password FROM {_tableName} WHERE username = @username",
            HasValidPassword
        );

        public bool Register() => ExecuteNonQuery(
            $"INSERT INTO {_tableName} (username, password) VALUES (@username, @password)",
            ("@username", Username),
            ("@password", HashPassword(Password))
        );

        public bool UserExists() => ExecuteScalarQuery<bool>(
            $"SELECT EXISTS(SELECT 1 FROM {_tableName} WHERE username = @username)",
            ("@username", Username)
        );

        public static bool ValidatePassword(string password) => PasswordValidator.IsMatch(password);

        public abstract void SetupProfile();

        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        private bool ExecuteAuthenticationQuery(string query, Func<MySqlDataReader, bool> validator)
        {
            try
            {
                _dbConnection.OpenConnection();
                using (var cmd = CreateCommand(query, ("@username", Username)))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        return reader.Read() && validator(reader);
                    }
                }
            }
            finally
            {
                _dbConnection.CloseConnection();
            }
        }

        private bool ExecuteNonQuery(string query, params (string, object)[] parameters)
        {
            try
            {
                _dbConnection.OpenConnection();
                using (var cmd = CreateCommand(query, parameters))
                {
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            finally
            {
                _dbConnection.CloseConnection();
            }
        }

        private T ExecuteScalarQuery<T>(string query, params (string, object)[] parameters)
        {
            try
            {
                _dbConnection.OpenConnection();
                using (var cmd = CreateCommand(query, parameters))
                {
                    return (T)Convert.ChangeType(cmd.ExecuteScalar(), typeof(T));
                }
            }
            finally
            {
                _dbConnection.CloseConnection();
            }
        }

        private MySqlCommand CreateCommand(string query, params (string, object)[] parameters)
        {
            var cmd = new MySqlCommand(query, _dbConnection._connection);
            foreach (var (name, value) in parameters)
            {
                cmd.Parameters.AddWithValue(name, value);
            }
            return cmd;
        }

        private bool HasValidPassword(MySqlDataReader reader) =>
            reader.GetString("password") == HashPassword(Password);
    }
}
