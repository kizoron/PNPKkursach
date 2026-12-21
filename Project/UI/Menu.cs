using Project.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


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


                }
                
            }
        }
    }
}
