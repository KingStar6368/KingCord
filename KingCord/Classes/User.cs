using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KingCord.Classes
{
    [Serializable]
    public class User
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public static List<User> GenerateUserListByClientList(List<Client> clients)
        {
            List<User> users = new List<User>();
            clients.ForEach((x) =>
            {
                users.Add(new User()
                {
                    UserId = x.UserId,
                    UserName = x.UserName,
                });
            });
            return users;
        }
    }
}
