using Project.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Project.Data;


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
                Console.WriteLine("4. Составить ведомость поулчения з/п");
                Console.WriteLine("5. Статистика зарплаты сотрудников");
                Console.WriteLine("6. Выход");


                string input = Console.ReadLine();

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
                        string path = Path.Combine("..", "..", "..", "Info", "salary.txt");

                        if (File.Exists(path))
                        {
                            StatementByDepartments(employees, departments);
                        }
                        else
                        {
                            Console.WriteLine("Сначало необходимо сделать расчет зарплаты!");
                            Console.WriteLine("Чтобы продолжить нажмите любую кнопку...");
                            Console.ReadKey();
                        }
                        break;

                    case "5":
                        path = Path.Combine("..", "..", "..", "Info", "salary.txt");

                        if (File.Exists(path))
                        {
                            SalaryStatistics(employees, departments);
                        }
                        else
                        {
                            Console.WriteLine("Сначало необходимо сделать расчет зарплаты!");
                            Console.WriteLine("Чтобы продолжить нажмите любую кнопку...");
                            Console.ReadKey();
                        }
                        break;




                }

            }
        }

        static void SalaryCalculation(List<Employee> employees)
        {
            Console.WriteLine("Расчет заработной платы");
            Console.WriteLine(new string('-', 115));
            Console.WriteLine($"| {"ID",-5} | {"ФИО",-30} | {"Стаж",-5} | {"Оклад",-10} | " +
                $"{"Премия",-10} | {"Начислено",-10} | {"Удержано",-10} | {"К выдаче",-10} |");
            Console.WriteLine(new string('-', 115));

            employees = employees.OrderBy(e => e.FullName).ToList();

            decimal totalBonus = 0;
            decimal totalWithheld = 0;
            decimal totalTotal = 0;

            string[] salaryLines = new string[employees.Count];
            for (int i = 0; i < employees.Count; i++)
            {
                int experience = DateTime.Today.Year - employees[i].HireDate.Year;

                decimal bonus = 0;
                if (experience  < 2)
                {
                    bonus = 0;
                }
                else if (experience > 2 && experience < 5)
                {
                    bonus = 0.2m * employees[i].Salary;
                }
                else if (experience >= 5 && experience < 10)
                {
                    bonus = 0.4m * employees[i].Salary;
                }
                else if (experience >= 10)
                {
                    bonus = 0.5m * employees[i].Salary;
                }
                totalBonus += bonus;

                decimal withheld = (bonus + employees[i].Salary) * 0.13m;
                totalWithheld += withheld;
                decimal total = bonus + employees[i].Salary - withheld;
                totalTotal += total;

                salaryLines[i] = $"| {employees[i].Id,-5} | {employees[i].FullName,-30} | {experience,-5} | " +
                    $"{employees[i].Salary,-10:N2} | {bonus,-10:N2} | {bonus + employees[i].Salary,-10:N2} | " +
                    $"{withheld,-10:N2} | {total,-10:N2} |";

                Console.WriteLine(new string('-', 115));
                Console.WriteLine(salaryLines[i]);

            }

            Console.WriteLine(new string('-', 115));
            string totalLine = $"| {"Итого: ",72} | {totalBonus,-10:N2} | {totalWithheld,-10:N2} | {totalTotal,-10:N2} |";
            Console.WriteLine(totalLine);
            Console.WriteLine(new string('-', 115));

            FileStorage.SaveSalaryCalculation(salaryLines, totalLine);

            Console.WriteLine("Данные сохранены в текстовый файл. Чтобы продолжить нажмите любую кнопку...");
            Console.ReadKey();
        }

        static void StatementByDepartments(List<Employee> employees, List<Department> departments)
        {
            Console.Clear();

            string path = Path.Combine("..", "..", "..", "Info", "salary.txt");
            string[] lines = File.ReadAllLines(path);

            for (int i = 0; i < departments.Count; i++) // каждый отедел
            {
                Console.WriteLine(new string('-', 67));
                Console.WriteLine($"| {"Отдел: ",-10} | {departments[i].DepartmentName,-50} |");
                Console.WriteLine(new string('-', 67));
                Console.WriteLine($"| {"ID",-5} | {"ФИО",-30} | {"Сумма",-10} | {"Подпись",-9} |");
                Console.WriteLine(new string('-', 67));

                decimal totalSalary = 0;
                for (int j = 0; j < employees.Count; j++) // ищет среди всех сотрудников
                {
                    if (employees[j].Department == departments[i].DepartmentName) // у кого совпадает отдел
                    {
                        foreach (string line in lines) // из списка зарплат
                        {
                            if (employees[j].Id.ToString() == line.Substring(2, 3)) // данные о сотрудника по айди
                            {
                                string[] splittedLine = line.Split("|");

                                decimal salary = decimal.Parse(splittedLine[8].Trim());
                                totalSalary += salary;

                                Console.WriteLine($"| {employees[j].Id,-5} | {employees[j].FullName,-30} | {salary,-10} | {"",-9} |");
                                Console.WriteLine(new string('-', 67));
                            }
                        }
                    }
                }

                Console.WriteLine($"| {"Итого: ",38} | {totalSalary,-10} | {"Подпись",-9} |");
                Console.WriteLine(new string('-', 67));
                Console.WriteLine();
            }

            Console.WriteLine("Чтобы продолжить нажмите любую кнопку...");
            Console.ReadKey();
        }

        static void SalaryStatistics(List<Employee> employees, List<Department> departments)
        {
            Console.Clear();

            string path = Path.Combine("..", "..", "..", "Info", "salary.txt");
            string[] lines = File.ReadAllLines(path);

            for (int i = 0; i < departments.Count; i++) // каждый отдел
            {
                Console.WriteLine("Отдел: " + departments[i].DepartmentName);

                decimal totalSalary = 0;
                decimal minimalSalary = decimal.MaxValue;
                decimal maximalSalary = 0;

                int employeeCount = 0;
                for (int j = 0; j < employees.Count; j++) // ищет среди сотрудников
                {
                    if (employees[j].Department == departments[i].DepartmentName) // тех кто им принадлежит.
                    {
                        foreach (string line in lines) // из списка зарплат
                        {
                            if (employees[j].Id.ToString() == line.Substring(2, 3)) // ищется тот самый сотрудник
                            {
                                string[] splittedLine = line.Split("|");

                                decimal salary = decimal.Parse(splittedLine[8].Trim());
                                totalSalary += salary;

                                if (salary > maximalSalary)
                                {
                                    maximalSalary = salary;
                                }
                                if (salary < minimalSalary)
                                {
                                    minimalSalary = salary;
                                }

                                employeeCount++;
                            }
                        }
                    }
                }

                Console.WriteLine("Максимальная зарплата: " + maximalSalary);
                Console.WriteLine("Средняя зарплата: " + (totalSalary / employeeCount));
                Console.WriteLine("Максимальная зарплата: " + minimalSalary);
                Console.WriteLine();
            }

            Console.WriteLine($"Чтобы продолжить нажмите любую кнопку...");
            Console.ReadKey();
        }



    }
}

