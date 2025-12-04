using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2048ClassLibrery
{
    public class UserStorage
    {
        public static void Save(User user)
        {
            var userResults = GetAll();
            userResults.Add(user);
            Save(userResults);
        }

        public static List<User> GetAll()
        {
            if (!FileProvider.Exists("gameStats.json"))
            {
                return new List<User>();
            }
            var value = FileProvider.GetValue("gameStats.json");
            var userResults = JsonConvert.DeserializeObject<List<User>>(value);
            return userResults;
        }

        static void Save(List<User> usersResults)
        {
            var jsonData = JsonConvert.SerializeObject(usersResults, Formatting.Indented);
            FileProvider.Replace("gameStats.json", jsonData);
        }
    }
}
