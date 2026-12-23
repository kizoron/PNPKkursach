using Project.Data;
using Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Project.UI
{
    public class LoginMenu
    {
        public static void Start(List<Employee> employees, List<Department> departments, List<Position> positions)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Авторизация ---");
                Console.Write("Логин: ");
                string login = Console.ReadLine() ?? "";

                Console.Write("Пароль: ");
                string password = Console.ReadLine() ?? "";

                User? user = UserStorage.Authenticate(login, password);

                if (user == null)
                {
                    Console.WriteLine("Неверный логин или пароль.");
                    Console.WriteLine("Нажмите любую клавишу...");
                    Console.ReadKey();
                    continue;
                }

                if (user.Role == UserRole.Admin)
                {
                    UI.Menu(employees, departments, positions);
                }
                else
                {
                    Employee? employee = employees.FirstOrDefault(e =>
                        e.Id.ToString("D3") == user.EmployeeId);

                    if (employee == null)
                    {
                        Console.WriteLine(
                            "Учётная запись не связана с существующим сотрудником.");
                        Console.WriteLine("Обратитесь к администратору.");
                        Console.ReadKey();
                        continue;
                    }

                    UserMenu.Show(employee);
                }
            }
        }
    }
}
