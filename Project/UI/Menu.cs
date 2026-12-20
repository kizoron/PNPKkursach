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
                Console.WriteLine("Все работает!");
                Console.ReadKey();
            }
        }
    }
}
