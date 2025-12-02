using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Khin_Zaw_Oo_ADI.Classes
{
    internal class UFactory
    {
        public User RetrieveUser(string userType)
        {
            User user = null;
            if (userType == "Client")
            {
                user = new Client();
            }
            else if (userType == "Freelancer")
            {
                user = new Freelancer();
            }
            return user;
        }
    }
}
