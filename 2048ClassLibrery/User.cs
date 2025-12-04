using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2048ClassLibrery
{
    public class User
    {
        public string Name;
        public string Score;

        public User(string name)
        {
            Name = name;
            Score = string.Empty;
        }
    }
}
