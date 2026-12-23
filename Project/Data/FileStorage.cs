using Project.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data
{
    public class FileStorage
    {
        public static List<Employee> LoadEmployees(string fileName) // метод считывает и создает список работников
        {
            var employees = new List<Employee>();
            string[] employeeTotalInfo = File.ReadAllLines(fileName);

            for (int i = 0; i < employeeTotalInfo.Length; i++)
            {
                string[] employeeInfo = employeeTotalInfo[i].Split(';');

                try
                {
                    Employee employee = new ()
                    {
                        Id = int.Parse(employeeInfo[0]),
                        FullName = employeeInfo[1],
                        BirthDate = DateTime.Parse(employeeInfo[2]),
                        Gender = employeeInfo[3],
                        Address = employeeInfo[4],
                        Department = employeeInfo[5],
                        Position = employeeInfo[6],
                        Salary = decimal.Parse(employeeInfo[7], System.Globalization.CultureInfo.InvariantCulture),
                        HireDate = DateTime.Parse(employeeInfo[8])
                    };

                    employees.Add(employee);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка в строке {i + 1}: {ex.Message}");
                }
            }

            return employees;
        }

        public static List<Department> LoadDepartments(string fileName) // метод считывает и создает список отделов
        {
            var departments = new List<Department>();
            string[] departmentTotal = File.ReadAllLines(fileName);

            foreach (var departmentName in departmentTotal)
            {
                Department department = new()
                {
                    DepartmentName = departmentName,
                };

                departments.Add(department);
            }

            return departments;
        }

        public static List<Position> LoadPosition(string fileName, List<Department> departments) // метод считывает и создает список названий должностей
        {
            var positions = new List<Position>();
            string[] PositionTotalInfo = File.ReadAllLines(fileName);

            for (int i = 0; i < PositionTotalInfo.Length; i++)
            {
                string[] positionInfo = PositionTotalInfo[i].Split(';');

                try
                {
                    if (departments.Exists(d => d.DepartmentName == positionInfo[0]))
                    {
                        Department dept = departments.First(d => d.DepartmentName == positionInfo[0]);
                        Position position = new()
                        {
                            DepartmentName = dept,
                            DepartmentPosition = positionInfo[1],
                        };

                        positions.Add(position);
                    }
                    else
                    {
                        throw new Exception();
                    }                 
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка в строке {i}: {ex.Message}");
                }
            }

            return positions;
        }

        public static void SaveEmployees(List<Employee> employees)
        {
            string path = Path.Combine("..", "..", "..", "Info", "employee.txt");

            var lines = new List<string>();
            foreach (Employee employee in employees)
            {
                string line = $"{employee.Id:D3};{employee.FullName};" +
                              $"{employee.BirthDate:dd.MM.yyyy};{employee.Gender};" +
                              $"{employee.Address};{employee.Department};{employee.Position};" +
                              $"{employee.Salary.ToString(System.Globalization.CultureInfo.InvariantCulture)};" +
                              $"{employee.HireDate:dd.MM.yyyy}";
                lines.Add(line);
            }

            File.WriteAllLines(path, lines);
        }

        public static void SaveDepartments(List<Department> departments)
        {
            string path = Path.Combine("..", "..", "..", "Info", "department.txt");

            var lines = new List<string>();
            foreach (Department department in departments)
            {
                string line = department.DepartmentName;
                lines.Add(line);
            }

            File.WriteAllLines(path, lines);
        }

        public static void SavePositions(List<Position> positions)
        {
            string path = Path.Combine("..", "..", "..", "Info", "position.txt");

            var lines = new List<string>();
            foreach (Position position in positions)
            {
                string line = $"{position.DepartmentName.DepartmentName};{position.DepartmentPosition}";
                lines.Add(line);
            }

            File.WriteAllLines(path, lines);
        }

        public static void SaveSalaryCalculation(string[] salaryLines, string totalLine)
        {
            string path = Path.Combine("..", "..", "..", "Info", "salary.txt");

            var lines = new List<string>();
            foreach (string line in salaryLines)
            {
                lines.Add(line);
            }

            lines.Add(totalLine);
            File.WriteAllLines(path, lines);
        }

    }
}
