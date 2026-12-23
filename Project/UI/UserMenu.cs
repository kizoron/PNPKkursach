using Project.Models;
using System;

namespace Project.UI
{
    public class UserMenu
    {
        public static void Show(Employee employee)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Личный кабинет сотрудника ---");
                Console.WriteLine($"Здравствуйте, {employee.FullName}!");
                Console.WriteLine();
                Console.WriteLine("1. Рассчитать мою зарплату");
                Console.WriteLine("2. Выход");

                string input = Console.ReadLine() ?? "";

                switch (input)
                {
                    case "1":
                        ShowSalary(employee);
                        break;

                    case "2":
                        return;

                    default:
                        Console.WriteLine("Неверный пункт меню.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void ShowSalary(Employee employee)
        {
            Console.Clear();

            DateTime today = DateTime.Today;
            int experience = today.Year - employee.HireDate.Year;

            if (today < employee.HireDate.AddYears(experience))
                experience--;

            decimal bonusPercent = 0;

            if (experience >= 3 && experience <= 5)
                bonusPercent = 0.2m;
            else if (experience > 5 && experience <= 10)
                bonusPercent = 0.4m;
            else if (experience > 10)
                bonusPercent = 0.5m;

            decimal bonus = employee.Salary * bonusPercent;
            decimal accrued = employee.Salary + bonus;
            decimal tax = accrued * 0.13m;
            decimal netSalary = accrued - tax;

            Console.WriteLine("--- Расчёт заработной платы ---");
            Console.WriteLine($"Сотрудник: {employee.FullName}");
            Console.WriteLine($"Табельный номер: {employee.Id:D3}");
            Console.WriteLine($"Стаж: {experience} лет");
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Оклад:       {employee.Salary:N2}");
            Console.WriteLine($"Премия:      {bonus:N2}");
            Console.WriteLine($"Начислено:   {accrued:N2}");
            Console.WriteLine($"Налог (13%): {tax:N2}");
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"К выдаче:    {netSalary:N2}");
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}
