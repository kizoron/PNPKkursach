using Project.Models;
using Project.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace Project.UI
{
    public class UI
    {
        public static void Menu(List<Employee> employees, List<Department> departments, List<Position> positions)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("\t --- Главное меню ---");
                Console.WriteLine("1. Поиск/Сортировка данных");
                Console.WriteLine("2. Редактирование данных");
                Console.WriteLine("3. Расчет зарплаты сотрудников");
                Console.WriteLine("4. Составить ведомость получения з/п");
                Console.WriteLine("5. Статистика зарплаты сотрудников");
                Console.WriteLine("6. Справка о программе и авторе");
                Console.WriteLine("7. Экспорт данных в Excel");
                Console.WriteLine("8. Выход");

                string input = Console.ReadLine() ?? "";

                switch (input)
                {
                    case "1":
                        UISearchSort.SearchSortMenu(employees);
                        break;

                    case "2":
                        UIRedact.RedactMenu(employees, departments, positions);
                        break;

                    case "3":
                        SalaryCalculation(employees);
                        break;

                    case "4":
                        StatementByDepartments(employees, departments);
                        break;

                    case "5":
                        SalaryStatistics(employees, departments);
                        break;

                    case "6":
                        HelpMenu.Show();
                        break;

                    case "7":
                        ExportMenu(employees, departments);
                        break;

                    case "8":
                        return;
                }
            }
        }

        //вычисляет стаж в полных годах
        private static int CalculateExperience(DateTime hireDate)
        {
            DateTime today = DateTime.Today;

            int experience = today.Year - hireDate.Year;

            if (hireDate.Date > today.AddYears(-experience))
            {
                experience--;
            }

            return experience;
        }

        // Рассчитывает размер премии
        private static decimal CalculateBonus(decimal salary, int experience)
        {
            if (experience < 3)
                return 0;

            if (experience <= 5)
                return salary * 0.2m;

            if (experience <= 10)
                return salary * 0.4m;

            return salary * 0.5m;
        }

        private static List<SalaryResult> CalculateSalaryResults(List<Employee> employees)
        {
            List<SalaryResult> results = new();

            foreach (Employee employee in employees)
            {
                int experience = CalculateExperience(employee.HireDate);

                decimal bonus = CalculateBonus(employee.Salary, experience);

                decimal accrued = employee.Salary + bonus;

                decimal tax = accrued * 0.13m;

                decimal netSalary = accrued - tax;

                SalaryResult result = new()
                {
                    Employee = employee,
                    Experience = experience,
                    BaseSalary = employee.Salary,
                    Bonus = bonus,
                    Accrued = accrued,
                    Tax = tax,
                    NetSalary = netSalary
                };

                results.Add(result);
            }

            return results;
        }

        private static void SalaryCalculation(List<Employee> employees)
        {
            Console.Clear();

            Console.WriteLine("Расчет заработной платы");
            Console.WriteLine(new string('-', 115));
            Console.WriteLine(
                $"| {"ID",-5} | {"ФИО",-30} | {"Стаж",-5} | " +
                $"{"Оклад",-10} | {"Премия",-10} | {"Начислено",-10} | " +
                $"{"Удержано",-10} | {"К выдаче",-10} |");

            Console.WriteLine(new string('-', 115));

            List<SalaryResult> results = CalculateSalaryResults(employees);

            results = results
                .OrderBy(r => r.Employee.FullName)
                .ToList();

            decimal totalBonus = 0;
            decimal totalTax = 0;
            decimal totalNetSalary = 0;

            string[] salaryLines = new string[results.Count];

            for (int i = 0; i < results.Count; i++)
            {
                SalaryResult result = results[i];

                totalBonus += result.Bonus;
                totalTax += result.Tax;
                totalNetSalary += result.NetSalary;

                salaryLines[i] =
                    $"| {result.Employee.Id,-5} | " +
                    $"{result.Employee.FullName,-30} | " +
                    $"{result.Experience,-5} | " +
                    $"{result.BaseSalary,-10:N2} | " +
                    $"{result.Bonus,-10:N2} | " +
                    $"{result.Accrued,-10:N2} | " +
                    $"{result.Tax,-10:N2} | " +
                    $"{result.NetSalary,-10:N2} |";

                Console.WriteLine(salaryLines[i]);
                Console.WriteLine(new string('-', 115));
            }

            string totalLine =
                $"| {"Итого:",72} | {totalBonus,-10:N2} | " +
                $"{totalTax,-10:N2} | {totalNetSalary,-10:N2} |";

            Console.WriteLine(totalLine);
            Console.WriteLine(new string('-', 115));

            FileStorage.SaveSalaryCalculation(salaryLines, totalLine);

            Console.WriteLine(
                "Данные сохранены в текстовый файл. Нажмите любую кнопку...");
            Console.ReadKey();
        }

        // Формирование ведомости по отделам
        private static void StatementByDepartments(List<Employee> employees, List<Department> departments)
        {
            Console.Clear();

            List<SalaryResult> results = CalculateSalaryResults(employees);

            foreach (Department department in departments)
            {
                Console.WriteLine(new string('-', 75));
                Console.WriteLine($"| Отдел: {department.DepartmentName, -64} |");
                Console.WriteLine(new string('-', 75));
                Console.WriteLine(
                    $"| {"ID",-5} | {"ФИО",-30} | {"Сумма",-15} | {"Подпись",-12} |");
                Console.WriteLine(new string('-', 75));

                decimal totalSalary = 0;

                var departmentEmployees = results
                    .Where(r => r.Employee.Department == department.DepartmentName)
                    .OrderBy(r => r.Employee.FullName);

                foreach (SalaryResult result in departmentEmployees)
                {
                    totalSalary += result.NetSalary;

                    Console.WriteLine(
                        $"| {result.Employee.Id,-5} | " +
                        $"{result.Employee.FullName,-30} | " +
                        $"{result.NetSalary,-15:N2} | {"",-12} |");
                }

                Console.WriteLine(new string('-', 75));
                Console.WriteLine(
                    $"| {"Итого:",38} | {totalSalary,-15:N2} | {"",-12} |");
                Console.WriteLine(new string('-', 75));
                Console.WriteLine();
            }

            Console.WriteLine("Нажмите любую кнопку чтобы продолжить...");
            Console.ReadKey();
        }

        // Статистика заработной платы по отделам
        private static void SalaryStatistics(List<Employee> employees, List<Department> departments)
        {
            Console.Clear();

            List<SalaryResult> results = CalculateSalaryResults(employees);

            foreach (Department department in departments)
            {
                var departmentEmployees = results
                    .Where(r => r.Employee.Department == department.DepartmentName)
                    .ToList();

                Console.WriteLine($"Отдел: {department.DepartmentName}");

                if (departmentEmployees.Count == 0)
                {
                    Console.WriteLine("В отделе нет сотрудников.");
                    Console.WriteLine();
                    continue;
                }

                decimal minSalary = departmentEmployees.Min(r => r.NetSalary);

                decimal maxSalary = departmentEmployees.Max(r => r.NetSalary);

                decimal averageSalary = departmentEmployees.Average(r => r.NetSalary);

                Console.WriteLine($"Минимальная зарплата: {minSalary:N2}");
                Console.WriteLine($"Максимальная зарплата: {maxSalary:N2}");
                Console.WriteLine($"Средняя зарплата: {averageSalary:N2}");

                Console.WriteLine();
            }

            Console.WriteLine("Нажмите любую кнопку чтобы продолжить...");
            Console.ReadKey();
        }

        // Меню экспорта данных в Excel
        private static void ExportMenu(
            List<Employee> employees,
            List<Department> departments)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("--- Экспорт данных в Excel ---");
                Console.WriteLine("1. Экспорт расчёта заработной платы");
                Console.WriteLine("2. Экспорт статистики по отделам");
                Console.WriteLine("3. Назад");

                string input = Console.ReadLine() ?? "";

                switch (input)
                {
                    case "1":
                        List<SalaryResult> salaryResults =
                            CalculateSalaryResults(employees);

                        ExcelExport.ExportSalaryCalculation(salaryResults);

                        Console.WriteLine("Расчёт зарплаты успешно экспортирован.");
                        Console.WriteLine("Файл: Info/salary_calculation.xlsx");
                        Console.ReadKey();
                        break;

                    case "2":
                        List<SalaryResult> statisticsResults =
                            CalculateSalaryResults(employees);

                        ExcelExport.ExportSalaryStatistics(
                            statisticsResults, departments);

                        Console.WriteLine("Статистика успешно экспортирована.");
                        Console.WriteLine("Файл: Info/salary_statistics.xlsx");
                        Console.ReadKey();
                        break;

                    case "3":
                        return;

                    default:
                        Console.WriteLine("Неверный пункт меню.");
                        Console.ReadKey();
                        break;
                }
            }
        }
       
     }

}