using System;

namespace Project.UI
{
    public class HelpMenu
    {
        public static void Show()
        {
            Console.Clear();

            Console.WriteLine("==================================================");
            Console.WriteLine("       ИНФОРМАЦИОННАЯ СИСТЕМА ДЛЯ БУХГАЛТЕРИИ");
            Console.WriteLine("==================================================");
            Console.WriteLine();

            Console.WriteLine("НАЗНАЧЕНИЕ ПРОГРАММЫ");
            Console.WriteLine("Программа предназначена для автоматизации");
            Console.WriteLine("учёта сотрудников организации и выполнения");
            Console.WriteLine("основных операций по расчёту заработной платы.");
            Console.WriteLine();

            Console.WriteLine("ОСНОВНЫЕ ВОЗМОЖНОСТИ");
            Console.WriteLine("- Авторизация пользователей и разграничение прав доступа.");
            Console.WriteLine("- Добавление, редактирование и удаление сотрудников.");
            Console.WriteLine("- Управление отделами и должностями.");
            Console.WriteLine("- Поиск сотрудников по различным критериям.");
            Console.WriteLine("- Сортировка данных сотрудников.");
            Console.WriteLine("- Расчёт заработной платы с учётом стажа и премии.");
            Console.WriteLine("- Формирование ведомостей по отделам.");
            Console.WriteLine("- Расчёт статистики заработной платы.");
            Console.WriteLine();

            Console.WriteLine("ИСПОЛЬЗУЕМЫЕ ТЕХНОЛОГИИ");
            Console.WriteLine("- Язык программирования: C#.");
            Console.WriteLine("- Платформа: .NET.");
            Console.WriteLine("- Среда разработки: Visual Studio.");
            Console.WriteLine("- Хранение данных: текстовые файлы.");
            Console.WriteLine();

            Console.WriteLine("СВЕДЕНИЯ ОБ АВТОРЕ");
            Console.WriteLine("Автор: Мурашко Данила Артемович");
            Console.WriteLine("Учебное заведение: Белорусско-Российский университет.");
            Console.WriteLine("Специальность: АСОИР");
            Console.WriteLine("Группа: 251");
            Console.WriteLine();

            Console.WriteLine("==================================================");
            Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }
    }
}