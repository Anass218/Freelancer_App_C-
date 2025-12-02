using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Khin_Zaw_Oo_ADI.Classes
{
    internal class DatabaseConnection:IDisposable
    {
        public readonly MySqlConnection _connection;

        private const string Server = "localhost";
        private const string Database = "fp_khin_zaw_oo";
        private const string Uid = "root";
        private const string Password = "root";
        private const string ConnectionTemplate = "SERVER={0};DATABASE={1};UID={2};PASSWORD={3};";

        public DatabaseConnection()
        {
            var connectionString = string.Format(ConnectionTemplate, Server, Database, Uid, Password);
            _connection = new MySqlConnection(connectionString);
        }

        public bool OpenConnection()
        {
            try
            {
                _connection.Open();
                return true;
            }
            catch (MySqlException ex)
            {
                HandleMySqlException(ex);
                return false;
            }
        }

        public bool CloseConnection()
        {
            try
            {
                _connection.Close();
                return true;
            }
            catch (MySqlException ex)
            {
                LogException(ex);
                return false;
            }
        }

        private static void HandleMySqlException(MySqlException ex)
        {
            string message;
            switch (ex.Number)
            {
                case 0:
                    message = "Cannot connect to server. Contact administrator.";
                    break;
                case 1045:
                    message = "Invalid username/password, please try again.";
                    break;
                default:
                    message = $"MySQL error number: {ex.Number}, message: {ex.Message}";
                    break;
            }

            Console.WriteLine(message);
        }

        private static void LogException(Exception ex) => Console.WriteLine(ex.Message);

        public void Dispose()
        {
            _connection?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
