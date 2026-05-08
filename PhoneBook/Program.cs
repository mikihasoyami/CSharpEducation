using System.IO;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace PhoneBook
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var PhoneBooks = PhoneBook.GetInstance();

            while (true)
            {
                Console.WriteLine("\n1. Показать всех абонентов");
                Console.WriteLine("2. Добавить абонента");
                Console.WriteLine("3. Удалить абонента");
                Console.WriteLine("4. Найти абонента по номеру");
                Console.WriteLine("5. Найти номер телефона по имени");
                Console.WriteLine("6. Изменить абонента");
                Console.WriteLine("0. Выйти");
                Console.Write("Выберите действие: ");
                var InputKey = Console.ReadLine();

                switch (InputKey)
                {
                    case "0":
                        Console.WriteLine("Удачи Вам! До новых встреч!");
                        return;

                    case "1":
                        foreach (var Item in PhoneBooks.GetAll())
                            Console.WriteLine($"Имя: {Item.Name} \t Телефон: {Item.PhoneNumber}");
                        break;

                    case "2":
                        Console.WriteLine("Введите Наименование абонента");
                        bool UseNextStep = false;

                        do
                        {
                            var Name = Console.ReadLine();
                            if (Name == null || Name == "")
                                Console.Write("Не введено наименование абонента, введите повторно: ");
                            else
                            {
                                Console.WriteLine("Введите номер телефона абонента");
                                var Phone = Console.ReadLine();
                                if (Phone == null || Phone == "")
                                    Console.Write("Не введен телефон абонента, введите повторно: ");
                                else
                                {
                                    PhoneBooks.AddAbonent(Name, Phone);
                                    break;
                                }
                            }
                        } while (true);
                        break;

                    case "3":
                        Console.WriteLine("Введите номер телефона абонента, которого необоходимо удалить");
                        var DelPhone = Console.ReadLine();
                        PhoneBooks.DelAbonent(DelPhone);
                        break;

                    case "4":
                        Console.Write("Введите номер телефона для поиска абонента: ");
                        var FindPhone = Console.ReadLine();
                        PhoneBooks.FindAbonentName(FindPhone);
                        break;

                    case "5":
                        Console.WriteLine("Введите имя абонента для поиска");
                        var FindName = Console.ReadLine();
                        PhoneBooks.FindAbonentPhone(FindName);
                        break;

                    case "6":
                        Console.WriteLine("Введите номер телефона абонента для изменения данных");
                        var AbonName = Console.ReadLine();
                        PhoneBooks.UpdateInfo(AbonName);
                        break;

                    default:
                        Console.WriteLine("Некорректное значение, повторите попытку.");
                        break;
                }
            }
        }
    }
}
