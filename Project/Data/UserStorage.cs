using Project.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace Project.Data
{
    public class UserStorage
    {
        private static readonly string FilePath =
            Path.Combine("..", "..", "..", "Info", "users.txt");

        private const int Iterations = 100000;

        //чтение всех учётных записей
        public static List<User> LoadUsers()
        {
            List<User> users = new List<User>();

            if (!File.Exists(FilePath))
                File.Create(FilePath).Close();

            string[] lines = File.ReadAllLines(FilePath);

            foreach (string line in lines)
            {
                string[] data = line.Split(';');

                if (data.Length != 5)
                    continue;

                if (!Enum.TryParse(data[3], out UserRole role))
                    continue;

                users.Add(new User
                {
                    Login = data[0],
                    PasswordHash = data[1],
                    Salt = data[2],
                    Role = role,
                    EmployeeId = data[4]
                });
            }

            return users;
        }

        //сохранение всех учётных записей
        public static void SaveUsers(List<User> users)
        {
            List<string> lines = new List<string>();

            foreach (User user in users)
            {
                lines.Add(
                    $"{user.Login};{user.PasswordHash};{user.Salt};" +
                    $"{user.Role};{user.EmployeeId}");
            }

            File.WriteAllLines(FilePath, lines);
        }

        //создание хеша пароля
        private static string HashPassword(string password, string salt)
        {
            byte[] saltBytes = Convert.FromBase64String(salt);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                saltBytes,
                Iterations,
                HashAlgorithmName.SHA256,
                32);

            return Convert.ToBase64String(hash);
        }

        //проверка пароля
        private static bool VerifyPassword(User user, string password)
        {
            string hash = HashPassword(password, user.Salt);

            return CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(hash),
                Convert.FromBase64String(user.PasswordHash));
        }

        //проверка логина и пароля
        public static User? Authenticate(string login, string password)
        {
            List<User> users = LoadUsers();

            User? user = users.FirstOrDefault(u =>
                u.Login.Equals(login, StringComparison.OrdinalIgnoreCase));

            if (user == null || !VerifyPassword(user, password))
                return null;

            return user;
        }

        //проверка существования логина
        public static bool LoginExists(string login)
        {
            return LoadUsers().Any(u =>
                u.Login.Equals(login, StringComparison.OrdinalIgnoreCase));
        }

        //создание учётной записи
        public static bool CreateUser(string login, string password, UserRole role, string employeeId)
        {
            List<User> users = LoadUsers();

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password) ||
                users.Any(u => u.Login.Equals(
                    login, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
            string salt = Convert.ToBase64String(saltBytes);

            User user = new User
            {
                Login = login,
                Salt = salt,
                PasswordHash = HashPassword(password, salt),
                Role = role,
                EmployeeId = employeeId
            };

            users.Add(user);
            SaveUsers(users);

            return true;
        }

        //удаление учётной записи сотрудника по табельному номеру
        public static void DeleteUserByEmployeeId(int employeeId)
        {
            List<User> users = LoadUsers();

            users.RemoveAll(u =>
                u.EmployeeId == employeeId.ToString("D3"));

            SaveUsers(users);
        }

        //изменение пароля
        public static bool ChangePassword(string login, string newPassword)
        {
            List<User> users = LoadUsers();

            User? user = users.FirstOrDefault(u =>
                u.Login.Equals(login, StringComparison.OrdinalIgnoreCase));

            if (user == null || string.IsNullOrWhiteSpace(newPassword))
                return false;

            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
            user.Salt = Convert.ToBase64String(saltBytes);
            user.PasswordHash = HashPassword(newPassword, user.Salt);

            SaveUsers(users);

            return true;
        }

        //смена пароля по табельному номеру сотрудника
        public static bool ChangePasswordByEmployeeId(int employeeId, string newPassword)
        {
            List<User> users = LoadUsers();

            User? user = users.FirstOrDefault(u =>
                u.EmployeeId == employeeId.ToString("D3"));

            if (user == null || string.IsNullOrWhiteSpace(newPassword))
                return false;

            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
            user.Salt = Convert.ToBase64String(saltBytes);
            user.PasswordHash = HashPassword(newPassword, user.Salt);

            SaveUsers(users);
            return true;
        }
    }
}
