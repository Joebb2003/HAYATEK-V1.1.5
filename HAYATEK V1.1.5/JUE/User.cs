using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HAYATEK_V1._1._5
{
    public class User
    {
        private string name;
        private string lastname;
        private string username;
        private string password;

        public string Name { get => name; set => name = value; }
        public string Lastname { get => lastname; set => lastname = value; }
        public string Username { get => username; set => username = value; }
        public string Password { get => password; set => password = value; }

        public void Register(String n, string ln, string us, string p)
        {
            name = n;
            lastname = ln;
            username = us;
            password = p;

        }

        public bool login(string us, string p)
        {
            if (username == us && password == p) return true;
            else return false;
        }
    }
}
