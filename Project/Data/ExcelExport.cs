using ClosedXML.Excel;
using Project.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Project.Data
{
    public class ExcelExport
    {
        private static readonly string FolderPath =
            Path.Combine("..", "..", "..", "Info");

        //экспорт расчёта заработной платы
        public static void ExportSalaryCalculation(List<SalaryResult> results)
        {
            Directory.CreateDirectory(FolderPath);

            using XLWorkbook workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("Расчёт зарплаты");

            //заголовок таблицы
            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "ФИО";
            worksheet.Cell(1, 3).Value = "Стаж";
            worksheet.Cell(1, 4).Value = "Оклад";
            worksheet.Cell(1, 5).Value = "Премия";
            worksheet.Cell(1, 6).Value = "Начислено";
            worksheet.Cell(1, 7).Value = "Удержано";
            worksheet.Cell(1, 8).Value = "К выдаче";

            int row = 2;

            decimal totalBonus = 0;
            decimal totalTax = 0;
            decimal totalNetSalary = 0;

            foreach (SalaryResult result in results.OrderBy(r => r.Employee.FullName))
            {
                worksheet.Cell(row, 1).Value = result.Employee.Id;
                worksheet.Cell(row, 2).Value = result.Employee.FullName;
                worksheet.Cell(row, 3).Value = result.Experience;
                worksheet.Cell(row, 4).Value = result.BaseSalary;
                worksheet.Cell(row, 5).Value = result.Bonus;
                worksheet.Cell(row, 6).Value = result.Accrued;
                worksheet.Cell(row, 7).Value = result.Tax;
                worksheet.Cell(row, 8).Value = result.NetSalary;

                totalBonus += result.Bonus;
                totalTax += result.Tax;
                totalNetSalary += result.NetSalary;

                row++;
            }

            // Итоговая строка
            worksheet.Cell(row, 2).Value = "ИТОГО";
            worksheet.Cell(row, 5).Value = totalBonus;
            worksheet.Cell(row, 7).Value = totalTax;
            worksheet.Cell(row, 8).Value = totalNetSalary;

            // Оформление таблицы
            worksheet.Range(1, 1, 1, 8).Style.Font.Bold = true;
            worksheet.Range(1, 1, 1, 8).Style.Fill.BackgroundColor =
                XLColor.LightBlue;

            worksheet.Range(row, 2, row, 8).Style.Font.Bold = true;
            worksheet.Range(row, 2, row, 8).Style.Fill.BackgroundColor =
                XLColor.LightGray;

            worksheet.Range(2, 4, row, 8)
                .Style.NumberFormat.Format = "#,##0.00";

            worksheet.Columns().AdjustToContents();

            string filePath = Path.Combine(
                FolderPath, "salary_calculation.xlsx");

            workbook.SaveAs(filePath);
        }

        // Экспорт статистики заработной платы по отделам
        public static void ExportSalaryStatistics(
            List<SalaryResult> results,
            List<Department> departments)
        {
            Directory.CreateDirectory(FolderPath);

            using XLWorkbook workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("Статистика");

            worksheet.Cell(1, 1).Value = "Отдел";
            worksheet.Cell(1, 2).Value = "Минимальная зарплата";
            worksheet.Cell(1, 3).Value = "Максимальная зарплата";
            worksheet.Cell(1, 4).Value = "Средняя зарплата";

            int row = 2;

            foreach (Department department in departments)
            {
                var departmentEmployees = results
                    .Where(r => r.Employee.Department == department.DepartmentName)
                    .ToList();

                worksheet.Cell(row, 1).Value = department.DepartmentName;

                if (departmentEmployees.Count > 0)
                {
                    worksheet.Cell(row, 2).Value =
                        departmentEmployees.Min(r => r.NetSalary);

                    worksheet.Cell(row, 3).Value =
                        departmentEmployees.Max(r => r.NetSalary);

                    worksheet.Cell(row, 4).Value =
                        departmentEmployees.Average(r => r.NetSalary);
                }

                row++;
            }

            worksheet.Range(1, 1, 1, 4).Style.Font.Bold = true;
            worksheet.Range(1, 1, 1, 4).Style.Fill.BackgroundColor =
                XLColor.LightBlue;

            worksheet.Range(2, 2, row - 1, 4)
                .Style.NumberFormat.Format = "#,##0.00";

            worksheet.Columns().AdjustToContents();

            string filePath = Path.Combine(
                FolderPath, "salary_statistics.xlsx");

            workbook.SaveAs(filePath);
        }
    }
}
