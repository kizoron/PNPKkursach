using System;
using System.IO;
using Project.Data;
using Project.UI;

namespace Project
{
    class Program
    {
        static void Main(string[] args)
        {
            string infoEmployeeFile = Path.Combine("..", "..", "..", "Info", "employee.txt");
            var employees = FileStorage.LoadEmployees(infoEmployeeFile);

            string infoDepartmentFile = Path.Combine("..", "..", "..", "Info", "department.txt");
            var departments = FileStorage.LoadDepartments(infoDepartmentFile);

            string infoPositionFile = Path.Combine("..", "..", "..", "Info", "position.txt");
            var positions = FileStorage.LoadPosition(infoPositionFile, departments);

            LoginMenu.Start(employees, departments, positions);
        }
    }
}
