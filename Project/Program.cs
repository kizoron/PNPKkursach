using System;
using Project.Data;
using Project.UI;

namespace Project
{
    class Program
    {
        static void Main(string[] args)
        {
            string infoEmployeeFile = Path.Combine("..", "..", "..", "Info", "employee.txt"); // относительный путь
            var employees = Data.FileStorage.LoadEmployees(infoEmployeeFile);

            string infoDepartmentFile = Path.Combine("..", "..", "..", "Info", "department.txt");
            var departments = Data.FileStorage.LoadDepartments(infoDepartmentFile);

            string infoPositionFile = Path.Combine("..", "..", "..", "Info", "position.txt");
            var positions = Data.FileStorage.LoadPosition(infoPositionFile, departments);

            UI.UI.Menu(employees, departments, positions);

            // 3. Сохраняем при выходе
            //Data.FileStorage.Save(employees, infoTextFile);
        }
    }
}