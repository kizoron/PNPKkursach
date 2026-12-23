using Project.Data;
using Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Project.UI
{
    public class UIRedact
    {
        public static void RedactMenu(List<Employee> employees, List<Department> departments, List<Position> positions)
        {
            Console.Clear();
            Console.WriteLine("\t--- Меню редактирования ---");
            Console.WriteLine("1. Редактирование сотрудников");
            Console.WriteLine("2. Редактирование отделов");
            Console.WriteLine("3. Редактирование должностей");
            Console.WriteLine("4. Назад");

            string inputModel = Console.ReadLine() ?? "";

            if (inputModel == "4")
                return;

            Console.WriteLine("1. Добавление записи");
            Console.WriteLine("2. Редактирование записи");
            Console.WriteLine("3. Удаление записи");

            string inputOperation = Console.ReadLine() ?? "";

            switch (inputModel)
            {
                case "1": // employee
                    if (inputOperation == "1")
                    {
                        Employee newEmployee = AddNewEmployee(departments, positions);

                        string login = "user" + newEmployee.Id.ToString("D3");
                        Console.Write("Введите пароль для учётной записи сотрудника: ");
                        string password = Console.ReadLine() ?? "";
                        if (UserStorage.CreateUser(login, password, UserRole.User, newEmployee.Id.ToString("D3")))
                        {
                            employees.Add(newEmployee);
                            FileStorage.SaveEmployees(employees);

                            Console.WriteLine($"Сотрудник добавлен. Сохраните данные." +
                                $"\n Логин: {login}" +
                                $"\n Пароль {password}");
                        }
                        else
                        {
                            Console.WriteLine("Не удалось создать учётную запись. Сотрудник не добавлен.");
                        }

                        Console.ReadKey();
                    }
                    else if (inputOperation == "2")
                    {
                        UISearchSort.OutputSorted(employees);
                        Console.WriteLine("Выберите ID сотрудника для редактирования:");
                        string inputID = Console.ReadLine() ?? "";
                        int index = employees.FindIndex(e => e.Id.ToString() == inputID);
                        if (index >= 0)
                        {
                            employees[index] = EditEmployee(departments, positions, employees[index]);
                            FileStorage.SaveEmployees(employees);
                        }
                        else
                        {
                            Console.WriteLine("Неверно введен ID! Чтобы продолжить нажмите любую кнопку...");
                            Console.ReadKey();
                        }
                    }
                    else if (inputOperation == "3")
                    {
                        UISearchSort.OutputSorted(employees);
                        Console.WriteLine("Выберите ID сотрудника для удаления:");
                        string inputID = Console.ReadLine() ?? "";
                        int index = employees.FindIndex(e => e.Id.ToString() == inputID);
                        if (index >= 0)
                        {
                            int employeeId = employees[index].Id;
                            UserStorage.DeleteUserByEmployeeId(employeeId);

                            employees.RemoveAt(index);
                            FileStorage.SaveEmployees(employees);
                        }
                        else
                        {
                            Console.WriteLine("Неверно введен ID! Чтобы продолжить нажмите любую кнопку...");
                            Console.ReadKey();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Неверно введенные данные. Чтобы продолжить нажмите любую кнопку...");
                        Console.ReadKey();
                    }
                    break;

                case "2": // department
                    if (inputOperation == "1")
                    {
                        Console.Clear();
                        Console.WriteLine("Введите название нового отдела:");
                        string inputDepartment = Console.ReadLine() ?? "";
                        if (!string.IsNullOrWhiteSpace(inputDepartment))
                        {
                            Department department = new()
                            {
                                DepartmentName = inputDepartment,
                            };
                            departments.Add(department);
                            FileStorage.SaveDepartments(departments);
                        }
                    }
                    else if (inputOperation == "2")
                    {
                        EditDepartment(employees, departments, positions);
                    }
                    else if (inputOperation == "3")
                    {
                        Console.Clear();
                        Console.WriteLine("Введите номер отдела для удаления:");
                        for (int i = 0; i < departments.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {departments[i].DepartmentName}");
                        }
                        string input = Console.ReadLine() ?? "";
                        if (int.TryParse(input, out int inputID) && inputID > 0 && inputID <= departments.Count)
                        {
                            if (!employees.Exists(e => e.Department == departments[inputID - 1].DepartmentName))
                            {
                                departments.RemoveAt(inputID - 1);
                                FileStorage.SaveDepartments(departments);
                            }
                            else
                            {
                                Console.WriteLine("Нельзя удалить отдел: в нём есть сотрудники. Нажмите любую кнопку...");
                                Console.ReadKey();
                            } 
                        }
                    }
                    break;
                case "3":
                    if (inputOperation == "1") // position
                    {
                        Console.Clear();
                        Console.WriteLine("Введите номер отдела, принадлежащему новая должность:");
                        for (int i = 0; i < departments.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {departments[i].DepartmentName}");
                        }
                        string inputDepartment = Console.ReadLine() ?? "";

                        if (int.TryParse(inputDepartment, out int inputID) && inputID > 0 && inputID <= departments.Count)
                        {
                            Console.WriteLine("Введите название должности:");
                            string inputPosition = Console.ReadLine() ?? "";
                            if (!string.IsNullOrWhiteSpace(inputPosition))
                            {
                                Position position = new()
                                {
                                    DepartmentName = departments[inputID - 1],
                                    DepartmentPosition = inputPosition
                                };
                                positions.Add(position);
                                FileStorage.SavePositions(positions);
                            }
                        }
                        
                    }
                    else if (inputOperation == "2")
                    {
                        EditPosition(employees, positions);
                    }
                    else if (inputOperation == "3")
                    {
                        Console.Clear();
                        Console.WriteLine("Введите номер должности для удаления:");
                        for (int i = 0; i < positions.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {positions[i].DepartmentPosition}");
                        }
                        string input = Console.ReadLine() ?? "";
                        if (int.TryParse(input, out int inputID) && inputID > 0 && inputID <= positions.Count)
                        {
                            if (!employees.Exists(e => e.Position == positions[inputID - 1].DepartmentPosition))
                            {
                                positions.RemoveAt(inputID - 1);
                                FileStorage.SavePositions(positions);
                            }
                            else
                            {
                                Console.WriteLine("Нельзя удалить позицию: есть сотрудники принадлежащее должности. Нажмите любую кнопку...");
                                Console.ReadKey();
                            }
                        }
                    }
                    break;
            }
        }

        private static void EditPosition(List<Employee> employees, List<Position> positions)
        {
            Console.Clear();
            Console.WriteLine("Введите номер должности для редактирования:");
            for (int i = 0; i < positions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {positions[i].DepartmentPosition}");
            }
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out int inputID) && inputID > 0 && inputID <= positions.Count)
            {
                Console.WriteLine($"Введите новое название должности (старое название: {positions[inputID - 1].DepartmentPosition}):");
                string inputPosition = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(inputPosition))
                {
                    foreach (Employee emp in employees.Where(e => e.Position == positions[inputID - 1].DepartmentPosition))
                        emp.Position = inputPosition;

                    positions[inputID - 1].DepartmentPosition = inputPosition;

                    FileStorage.SavePositions(positions);
                    FileStorage.SaveEmployees(employees);
                }
            }
        }

        private static void EditDepartment(List<Employee> employees, List<Department> departments, List<Position> positions)
        {
            Console.Clear();
            Console.WriteLine("Введите номер отдела для редактирования:");
            for (int i = 0; i < departments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {departments[i].DepartmentName}");
            }
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out int inputID) && inputID > 0 && inputID <= departments.Count)
            {
                Console.WriteLine($"Введите новое название отдела (старое название: {departments[inputID - 1].DepartmentName}):");
                string inputDepartment = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(inputDepartment))
                {
                    foreach (Employee emp in employees.Where(e => e.Department == departments[inputID - 1].DepartmentName))
                        emp.Department = inputDepartment;

                    foreach (Position position in positions.Where(p =>
                        p.DepartmentName.DepartmentName == departments[inputID - 1].DepartmentName))
                    {
                        position.DepartmentName.DepartmentName = inputDepartment;
                    }

                    departments[inputID - 1].DepartmentName = inputDepartment;

                    FileStorage.SaveDepartments(departments);
                    FileStorage.SaveEmployees(employees);
                }
            }
        }

        static Employee AddNewEmployee(List<Department> departments, List<Position> positions)
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Employee employee = new Employee();

                    // Id из последней строки файла
                    string lastLine = File.ReadLines(Path.Combine("..", "..", "..", "Info", "employee.txt"))
                                          .LastOrDefault() ?? "";
                    string idPart = lastLine.Length >= 3 ? lastLine[..3] : lastLine;
                    int lastId = int.TryParse(idPart, out int parsedId) ? parsedId : 0;
                    employee.Id = lastId + 1;

                    Console.WriteLine("Введите ФИО сотрудника:");
                    employee.FullName = Console.ReadLine() ?? "";
                    if (string.IsNullOrWhiteSpace(employee.FullName))
                    {
                        Console.WriteLine("ФИО не может быть пустым. Нажмите Enter...");
                        Console.ReadLine();
                        continue;
                    }

                    Console.WriteLine("Введите дату рождения (дд.мм.гггг):");
                    if (!DateTime.TryParse(Console.ReadLine(), out DateTime birthDate))
                    {
                        Console.WriteLine("Некорректная дата. Нажмите Enter...");
                        Console.ReadLine();
                        continue;
                    }
                    employee.BirthDate = birthDate;

                    Console.WriteLine("Введите пол сотрудника М/Ж:");
                    string gender = (Console.ReadLine() ?? "").Trim().ToUpper();
                    if (gender != "М" && gender != "Ж")
                    {
                        Console.WriteLine("Пол должен быть 'М' или 'Ж'. Нажмите Enter...");
                        Console.ReadLine();
                        continue;
                    }
                    employee.Gender = gender;

                    Console.WriteLine("Введите адрес жительства сотрудника (г. ****, ул. ***, д. **, кв. **):");
                    employee.Address = Console.ReadLine() ?? "";
                    if (string.IsNullOrWhiteSpace(employee.Address))
                    {
                        Console.WriteLine("Адрес не может быть пустым. Нажмите Enter...");
                        Console.ReadLine();
                        continue;
                    }

                    Console.WriteLine("Введите номер отдела сотрудника:");
                    for (int i = 0; i < departments.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {departments[i].DepartmentName}");
                    }
                        
                    string deptInput = Console.ReadLine() ?? "";
                    if (!int.TryParse(deptInput, out int inputDepartment) ||
                inputDepartment < 1 || inputDepartment > departments.Count)
                    {
                        Console.WriteLine($"Некорректный номер отдела (1..{departments.Count}). Нажмите Enter...");
                        Console.ReadLine();
                        continue;
                    }
                    employee.Department = departments[inputDepartment - 1].DepartmentName;

                    //должности только этого отдела
                    var availablePositions = positions
                        .Where(p => p.DepartmentName.DepartmentName == employee.Department)
                        .ToList();

                    if (availablePositions.Count == 0)
                    {
                        Console.WriteLine($"В отделе '{employee.Department}' нет должностей. Нажмите Enter...");
                        Console.ReadLine();
                        continue;
                    }

                    Console.WriteLine("Введите номер должности сотрудника:");
                    for (int i = 0; i < availablePositions.Count; i++)
                        Console.WriteLine($"{i + 1}. {availablePositions[i].DepartmentPosition}");

                    string posInput = Console.ReadLine() ?? "";
                    if (!int.TryParse(posInput, out int inputPosition) ||
                        inputPosition < 1 || inputPosition > availablePositions.Count)
                    {
                        Console.WriteLine($"Некорректный номер должности (1..{availablePositions.Count}). Нажмите Enter...");
                        Console.ReadLine();
                        continue;
                    }
                    employee.Position = availablePositions[inputPosition - 1].DepartmentPosition;

                    Console.WriteLine("Введите з/п сотрудника:");
                    employee.Salary = decimal.Parse(Console.ReadLine() ?? "");

                    Console.WriteLine("Введите дату трудоустройства (дд.мм.гггг):");
                    if (!DateTime.TryParse(Console.ReadLine(), out DateTime hireDate))
                    {
                        Console.WriteLine("Некорректная дата. Нажмите Enter...");
                        Console.ReadLine();
                        continue;
                    }
                    employee.HireDate = hireDate;

                    return employee;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    Console.WriteLine("Нажмите Enter для повтора...");
                    Console.ReadLine();
                }
            }
        }

        static Employee EditEmployee(List<Department> departments, List<Position> positions, Employee employee)
        {
            while (true)
            {
                try
                {
                    Console.Clear();                    

                    Console.WriteLine("Введите ФИО сотрудника:");
                    Console.WriteLine($"Текущее ФИО: {employee.FullName}. Чтобы оставить нажмите Enter...");

                    string inputFullName = Console.ReadLine() ?? "";
                    if (!string.IsNullOrWhiteSpace(inputFullName))
                    {
                        employee.FullName = inputFullName;
                    }

                    Console.WriteLine("Введите дату рождения (дд.мм.гггг):");
                    Console.WriteLine($"Текущая дата: {employee.BirthDate:dd.MM.yyyy}. Чтобы оставить нажмите Enter...");

                    string inputBirthDate = Console.ReadLine() ?? "";
                    if (!string.IsNullOrWhiteSpace(inputBirthDate))
                    {
                        if (!DateTime.TryParse(inputBirthDate, out DateTime birthDate))
                        {
                            Console.WriteLine("Некорректная дата. Нажмите Enter...");
                            Console.ReadLine();
                            continue;
                        }
                        employee.BirthDate = birthDate;
                    }

                    Console.WriteLine("Введите пол сотрудника М/Ж:");
                    Console.WriteLine($"Текущий пол: {employee.Gender}. Чтобы оставить нажмите Enter...");

                    string gender = (Console.ReadLine() ?? "").Trim().ToUpper();
                    if (!string.IsNullOrWhiteSpace(gender))
                    {
                        if (gender != "М" && gender != "Ж")
                        {
                            Console.WriteLine("Пол должен быть 'М' или 'Ж'. Нажмите Enter...");
                            Console.ReadLine();
                            continue;
                        }
                        employee.Gender = gender;
                    }
                    
                    Console.WriteLine("Введите адрес жительства сотрудника (г. ****, ул. ***, д. **, кв. **):");
                    Console.WriteLine($"Текущий адрес: {employee.Address}. Чтобы оставить нажмите Enter...");

                    string inputAddress = Console.ReadLine() ?? "";
                    if (!string.IsNullOrWhiteSpace(inputAddress))
                    {
                        employee.Address = inputAddress;
                    }

                    Console.WriteLine("Введите номер отдела сотрудника:");
                    Console.WriteLine($"Текущий отдел: {employee.Department}. Чтобы оставить нажмите Enter...");
                    for (int i = 0; i < departments.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {departments[i].DepartmentName}");
                    }

                    string deptInput = Console.ReadLine() ?? "";
                    if (!string.IsNullOrWhiteSpace(deptInput))
                    {
                        if (!int.TryParse(deptInput, out int inputDepartment) ||
                                inputDepartment < 1 || inputDepartment > departments.Count)
                        {
                            Console.WriteLine($"Некорректный номер отдела (1..{departments.Count}). Нажмите Enter...");
                            Console.ReadLine();
                            continue;
                        }
                        employee.Department = departments[inputDepartment - 1].DepartmentName;
                    }

                    //должности только этого отдела
                    var availablePositions = positions
                        .Where(p => p.DepartmentName.DepartmentName == employee.Department)
                        .ToList();

                    if (availablePositions.Count == 0)
                    {
                        Console.WriteLine($"В отделе '{employee.Department}' нет должностей. Нажмите Enter...");
                        Console.ReadLine();
                        continue;
                    }

                    Console.WriteLine("Введите номер должности сотрудника:");
                    Console.WriteLine($"Текущая должность: {employee.Position}. Чтобы оставить нажмите Enter...");

                    for (int i = 0; i < availablePositions.Count; i++)
                        Console.WriteLine($"{i + 1}. {availablePositions[i].DepartmentPosition}");

                    string posInput = Console.ReadLine() ?? "";
                    if (!string.IsNullOrWhiteSpace(posInput))
                    {
                        if (!int.TryParse(posInput, out int inputPosition) ||
                            inputPosition < 1 || inputPosition > availablePositions.Count)
                        {
                            Console.WriteLine($"Некорректный номер должности (1..{availablePositions.Count}). Нажмите Enter...");
                            Console.ReadLine();
                            continue;
                        }
                        employee.Position = availablePositions[inputPosition - 1].DepartmentPosition;
                    }


                    Console.WriteLine("Введите з/п сотрудника:");
                    Console.WriteLine($"Текущая з/п: {employee.Salary}. Чтобы оставить нажмите Enter...");

                    string inputSalary = Console.ReadLine() ?? "";
                    if (!string.IsNullOrWhiteSpace(inputSalary))
                    {
                        employee.Salary = decimal.Parse(inputSalary ?? "");
                    }

                    Console.WriteLine("Введите дату трудоустройства (дд.мм.гггг):");
                    Console.WriteLine($"Текущая дата: {employee.HireDate:dd.MM.yyyy}. Чтобы оставить нажмите Enter...");

                    string HireDate = Console.ReadLine() ?? "";
                    if (!string.IsNullOrWhiteSpace(HireDate))
                    {
                        if (!DateTime.TryParse(HireDate, out DateTime hireDate))
                        {
                            Console.WriteLine("Некорректная дата. Нажмите Enter...");
                            Console.ReadLine();
                            continue;
                        }
                        employee.HireDate = hireDate;
                    }

                    Console.Write("Изменить пароль учётной записи? (д/н): ");
                    string answer = (Console.ReadLine() ?? "").Trim().ToLower();

                    if (answer == "д")
                    {
                        Console.Write("Введите новый пароль: ");
                        string newPassword = Console.ReadLine() ?? "";

                        if (UserStorage.ChangePasswordByEmployeeId(
                            employee.Id, newPassword))
                        {
                            Console.WriteLine("Пароль успешно изменён.");
                        }
                        else
                        {
                            Console.WriteLine("Не удалось изменить пароль.");
                        }
                    }

                    return employee;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    Console.WriteLine("Нажмите Enter для повтора...");
                    Console.ReadLine();
                }
            }
        }


    }
}
