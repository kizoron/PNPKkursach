using Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

namespace Project.UI
{
    public class UISearchSort
    {
        public static void SearchSortMenu(List<Employee> employees)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\t --- Меню Поиска/Cортировки ---");
                Console.WriteLine("1. Поиск По ФИО сотрудника");
                Console.WriteLine("2. Поиск по названию отдела");
                Console.WriteLine("3. Поиск по должности сотрудника");
                Console.WriteLine("4. Поиск по дате приема на работу (дд.мм.гггг)");
                Console.WriteLine("\n5. Сортировка по ФИО сотрудников");
                Console.WriteLine("6. Сортировка по дате рождения");
                Console.WriteLine("7. Сортировка по названию отдела");
                Console.WriteLine("8. Назад");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                    case "2":
                    case "3":
                    case "4":
                        Console.WriteLine("Введите критерий поиска:");
                        string inputSearch = Console.ReadLine();
                        List<Employee> list = new List<Employee>();

                        foreach (Employee e in employees)
                        {
                            bool match = false;

                            if (input == "1")
                            {
                                match = e.FullName.Contains(inputSearch, StringComparison.OrdinalIgnoreCase);
                            }                                
                            else if (input == "2")
                            {
                                match = e.Department.Contains(inputSearch, StringComparison.OrdinalIgnoreCase);
                            }                                   
                            else if (input == "3")
                            {
                                match = e.Position.Contains(inputSearch, StringComparison.OrdinalIgnoreCase);
                            }                                   
                            else
                            {
                                if (!DateTime.TryParse(inputSearch, out DateTime targetDate))
                                {
                                    Console.WriteLine("Неверный формат даты. Используйте дд.мм.гггг");
                                    Console.WriteLine("Чтобы продолжить нажмите любую кнопку...");
                                    Console.ReadKey();
                                    break;
                                }
                                if (e.HireDate > targetDate)
                                {
                                    match = true;
                                }                             
                            }                                   

                            if (match)
                            {
                                list.Add(e);
                            }                                                       
                        }
                        if (list.Count > 0)
                        {
                            OutputSorted(list);
                            Console.WriteLine("Чтобы продолжить нажмите любую кнопку...");
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("По вашему запросу ничего на найдено.");
                            Console.WriteLine("Нажмите люблую кнопку чтобы продолжить...");
                            Console.ReadKey();
                        }
                        break;

                    case "5":
                        employees = employees.OrderBy(e => e.FullName).ToList();
                        OutputSorted(employees);
                        Console.WriteLine("Чтобы продолжить нажмите любую кнопку...");
                        Console.ReadKey();
                        break;
                    case "6":
                        employees = employees.OrderBy(e => e.BirthDate).ToList();
                        OutputSorted(employees);
                        Console.WriteLine("Чтобы продолжить нажмите любую кнопку...");
                        Console.ReadKey();
                        break;
                    case "7":
                        employees = employees.OrderBy(e => e.Department).ToList();
                        OutputSorted(employees);
                        Console.WriteLine("Чтобы продолжить нажмите любую кнопку...");
                        Console.ReadKey();
                        break;
                    case "8":
                        return;
                }
            }
        }

        public static void OutputSorted(List<Employee> list)
        {
            Console.Clear();

            Console.WriteLine(new string('-', 162));
            Console.WriteLine("|{0, -4}|{1, -30}|{2, -14}|{3, -4}|{4, -43}|{5, -15}|{6, -25}|{7, -5}|{8, -12}|",
                "Код", "ФИО", "Дата рождения","Пол", "Место жительства", "Отдел", "Должность", "з/п", "Дата приема");

            foreach (Employee e in list)
            {
                Console.WriteLine(new string('-', 162));
                Console.WriteLine("|{0, -4}|{1, -30}|{2, -14}|{3, -4}|{4, -43}|{5, -15}|{6, -25}|{7, -5}|{8, -12}|",
                    e.Id, e.FullName, e.BirthDate.ToString("dd.MM.yyyy"), e.Gender, e.Address, e.Department, e.Position, e.Salary, e.HireDate.ToString("dd.MM.yyyy"));
            }
            Console.WriteLine(new string('-', 162));
        }






    }
}
