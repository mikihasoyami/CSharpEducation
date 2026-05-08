using System.IO;
using System.Reflection.Metadata;

namespace PhoneBook
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Производим проверку на наличие созданного файла
            // Если файла нет, то создать и заполнить дефолтными данными
            string Path = "D:\\PhoneBook.txt";
            string [] Content = [];
            string Name;
            string Phone;
            string[,] DefContent =
                {
                    {"Иван", "89123453445"},
                    {"Александр", "899945566545"},
                    {"Максим", "89453452745"},
                    {"Алексей", "89677465639"},
                    {"Дмитрий", "89465768456"},
                    {"Георг", "89432546765"},
                    {"Артём", "89234367589"},
                    {"Леви", "89555556677"},
                };

            if (File.Exists(Path))
            {
                // Если по пути файл найден, тогда просто считываем и заполняем массив данными
                Console.WriteLine("Ушли сюда");
            }
            else
            {
                // Создаём файл и заполняем дефолтным контентом
                File.CreateText(Path);
                Console.WriteLine($"Файл успешно создан. Размер заполняемого массива: {DefContent.GetLength(0)}");

                string Line = "";
                for (int I = 0; I < DefContent.GetLength(0); I++)
                {
                    Line = Line + $"Имя:{DefContent[I, 0]};Телефон:{DefContent[I, 1]}\n";
                    File.WriteAllText(Path, Line);
                }
            }
        }
    }
}
