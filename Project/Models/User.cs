using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Models
{
    public enum UserRole
    {
        Admin,
        User
    }

    public class User
    {
        public string Login { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Salt { get; set; } = "";
        public UserRole Role { get; set; }
        public string EmployeeId { get; set; } = "";
    }
}