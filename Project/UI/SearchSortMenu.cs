using Project.Models;
using System;
using System.Collections.Generic;

namespace Project.UI
{
    public class UISearchSort
    {
        public static void SearchSortMenu(List<Employee> employees)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\t --- Меню Поиска/Сортировки ---");
                Console.WriteLine("1. Поиск по ФИО сотрудника");
                Console.WriteLine("2. Поиск по названию отдела");
                Console.WriteLine("3. Поиск по должности сотрудника");
                Console.WriteLine("4. Поиск по дате приема на работу (дд.мм.гггг)");
                Console.WriteLine("\n5. Сортировка по ФИО сотрудников");
                Console.WriteLine("6. Сортировка по дате рождения");
                Console.WriteLine("7. Сортировка по названию отдела");
                Console.WriteLine("8. Вложенная сортировка: отдел + ФИО");
                Console.WriteLine("9. Бинарный поиск по ФИО");
                Console.WriteLine("10. Назад");

                string input = Console.ReadLine() ?? "";

                switch (input)
                {
                    case "1":
                    case "2":
                    case "3":
                    case "4":
                        SearchEmployees(employees, input);
                        break;

                    case "5":
                        //сортировка пузырь
                        List<Employee> sortedByName = new List<Employee>(employees);
                        BubbleSort(sortedByName, (a, b) =>
                            string.Compare(a.FullName, b.FullName,
                                StringComparison.OrdinalIgnoreCase));

                        OutputSorted(sortedByName);
                        Pause();
                        break;

                    case "6":
                        //выборочная сортировка
                        List<Employee> sortedByBirth = new List<Employee>(employees);
                        SelectionSort(sortedByBirth, (a, b) =>
                            a.BirthDate.CompareTo(b.BirthDate));

                        OutputSorted(sortedByBirth);
                        Pause();
                        break;

                    case "7":
                        //сортировка вставками
                        List<Employee> sortedByDepartment = new List<Employee>(employees);
                        InsertionSort(sortedByDepartment, (a, b) =>
                            string.Compare(a.Department, b.Department,
                                StringComparison.OrdinalIgnoreCase));

                        OutputSorted(sortedByDepartment);
                        Pause();
                        break;

                    case "8":
                        //вложенная сортировка
                        List<Employee> nestedSorted = new List<Employee>(employees);

                        InsertionSort(nestedSorted, (a, b) =>
                        {
                            int departmentComparison = string.Compare(
                                a.Department, b.Department,
                                StringComparison.OrdinalIgnoreCase);

                            if (departmentComparison != 0)
                                return departmentComparison;

                            return string.Compare(
                                a.FullName, b.FullName,
                                StringComparison.OrdinalIgnoreCase);
                        });

                        OutputSorted(nestedSorted);
                        Pause();
                        break;

                    case "9":
                        BinarySearchByName(employees);
                        break;

                    case "10":
                        return;

                    default:
                        Console.WriteLine("Неверный пункт меню.");
                        Pause();
                        break;
                }
            }
        }

        public static void SearchEmployees(List<Employee> employees, string searchType)
        {
            Console.WriteLine("Введите критерий поиска:");
            string inputSearch = Console.ReadLine() ?? "";

            DateTime targetDate = DateTime.MinValue;
            if (searchType == "4" &&
                !DateTime.TryParse(inputSearch, out targetDate))
            {
                Console.WriteLine("Неверный формат даты. Используйте дд.мм.гггг.");
                Pause();
                return;
            }

            //метод линейного поиска
            List<Employee> result = LinearSearch(employees, e =>
            {
                switch (searchType)
                {
                    case "1":
                        return e.FullName.Contains(inputSearch,
                            StringComparison.OrdinalIgnoreCase);

                    case "2":
                        return e.Department.Contains(inputSearch,
                            StringComparison.OrdinalIgnoreCase);

                    case "3":
                        return e.Position.Contains(inputSearch,
                            StringComparison.OrdinalIgnoreCase);

                    case "4":
                        return e.HireDate >= targetDate;

                    default:
                        return false;
                }
            });

            if (result.Count > 0)
                OutputSorted(result);
            else
                Console.WriteLine("По вашему запросу ничего не найдено.");

            Pause();
        }

        //проверяет каждого сотрудника по заданному условию.
        public static List<Employee> LinearSearch(List<Employee> employees, Func<Employee, bool> condition)
        {
            List<Employee> result = new List<Employee>();

            foreach (Employee employee in employees)
            {
                if (condition(employee))
                    result.Add(employee);
            }

            return result;
        }

        //бинарный поиск по ФИО
        public static void BinarySearchByName(List<Employee> employees)
        {
            Console.WriteLine("Введите ФИО для поиска:");
            string searchName = Console.ReadLine() ?? "";

            // Для бинарного поиска список должен быть отсортирован
            List<Employee> sorted = new List<Employee>(employees);

            InsertionSort(sorted, (a, b) =>
                string.Compare(a.FullName, b.FullName,
                    StringComparison.OrdinalIgnoreCase));

            int left = 0;
            int right = sorted.Count - 1;
            int foundIndex = -1;

            while (left <= right)
            {
                int middle = left + (right - left) / 2;

                int comparison = string.Compare(
                    sorted[middle].FullName,
                    searchName,
                    StringComparison.OrdinalIgnoreCase);

                if (comparison == 0)
                {
                    foundIndex = middle;
                    break;
                }
                else if (comparison < 0)
                {
                    left = middle + 1;
                }
                else
                {
                    right = middle - 1;
                }
            }

            if (foundIndex != -1)
            {
                //выводим всех сотрудников с таким ФИО
                //если в базе есть совпадающие имена
                List<Employee> result = new List<Employee>();

                for (int i = 0; i < sorted.Count; i++)
                {
                    if (string.Equals(sorted[i].FullName, searchName,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        result.Add(sorted[i]);
                    }
                }

                OutputSorted(result);
            }
            else
            {
                Console.WriteLine("Сотрудник не найден.");
            }

            Pause();
        }

        //сортировка пузырьком
        public static void BubbleSort(
            List<Employee> list,
            Comparison<Employee> comparison)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = 0; j < list.Count - i - 1; j++)
                {
                    if (comparison(list[j], list[j + 1]) > 0)
                    {
                        Employee temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
        }

        //сортировка выбором
        public static void SelectionSort(
            List<Employee> list,
            Comparison<Employee> comparison)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < list.Count; j++)
                {
                    if (comparison(list[j], list[minIndex]) < 0)
                        minIndex = j;
                }

                if (minIndex != i)
                {
                    Employee temp = list[i];
                    list[i] = list[minIndex];
                    list[minIndex] = temp;
                }
            }
        }

        //сортировка вставками
        public static void InsertionSort(
            List<Employee> list,
            Comparison<Employee> comparison)
        {
            for (int i = 1; i < list.Count; i++)
            {
                Employee key = list[i];
                int j = i - 1;

                while (j >= 0 && comparison(list[j], key) > 0)
                {
                    list[j + 1] = list[j];
                    j--;
                }

                list[j + 1] = key;
            }
        }

        public static void OutputSorted(List<Employee> list)
        {
            Console.Clear();

            Console.WriteLine(new string('-', 162));
            Console.WriteLine("|{0, -4}|{1, -30}|{2, -14}|{3, -4}|{4, -43}|{5, -15}|{6, -25}|{7, -5}|{8, -12}|",
                "Код", "ФИО", "Дата рождения", "Пол", "Место жительства",
                "Отдел", "Должность", "з/п", "Дата приема");

            foreach (Employee e in list)
            {
                Console.WriteLine(new string('-', 162));
                Console.WriteLine("|{0, -4}|{1, -30}|{2, -14}|{3, -4}|{4, -43}|{5, -15}|{6, -25}|{7, -5}|{8, -12}|",
                    e.Id, e.FullName, e.BirthDate.ToString("dd.MM.yyyy"),
                    e.Gender, e.Address, e.Department, e.Position,
                    e.Salary, e.HireDate.ToString("dd.MM.yyyy"));
            }

            Console.WriteLine(new string('-', 162));
        }

        private static void Pause()
        {
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}
