using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Shop.Helpers
{
    public static class CurrentUser
    {
        public const int AdminRole = 1;
        public const int ManagerRole = 2;
        public const int ClientRole = 3;

        public static int IdUser { get; private set; }
        public static int IdRole { get; private set; }
        public static string FullName { get; private set; }
        public static string RoleName { get; private set; }

        public static bool IsGuest { get { return IdRole == 0; } }
        public static bool IsAdmin { get { return IdRole == AdminRole; } }
        public static bool IsManager { get { return IdRole == ManagerRole; } }


        public static bool CanFilterProducts { get { return IsAdmin || IsManager; } }
        public static bool CanViewOrders { get { return IsAdmin || IsManager; } }


        public static string FullNameOf(User u)
        {
            return Regex.Replace(u.Surname + " " + u.Name + " " + u.LastName, @"\s+", " ").Trim();
        }

        public static void Set(User user, string roleName)
        {
            IdUser = user.ID;
            IdRole = user.IDRole;
            FullName = FullNameOf(user);
            RoleName = (roleName ?? "").Trim();
        }

        public static void SetGuest()
        {
            IdUser = 0;
            IdRole = 0;
            FullName = "Гость";
            RoleName = "Гость";
        }

        public static void Clear()
        {
            IdUser = 0;
            IdRole = 0;
            FullName = null;
            RoleName = null;
        }
    }
}
