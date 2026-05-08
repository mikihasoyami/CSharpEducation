using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using static PhoneBook.Program;

namespace PhoneBook
{
    public class PhoneBook
    {
        private static PhoneBook Instance;
        private List<Abonent> Abonents = new List<Abonent>();
        string Path = "D:\\PhoneBook.txt";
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
        private PhoneBook() 
        {
            LoadFromFile();
        }

        private void AddToList()
        {
            var Lines = File.ReadAllLines(Path);
            foreach (var Line in Lines)
            {
                var Parts = Line.Split(';');
                if (Parts.Length == 2)
                    Abonents.Add(new Abonent(Parts[0], Parts[1]));
            }
        }

        // Подгружаем из файла всю инфу и записываем в список
        private void LoadFromFile()
        {
            Abonents.Clear();
            if (File.Exists(Path))
                AddToList();
            else
            {
                SetDefList();
                AddToList();
            }
        }

        // Сохраняем в файл
        private void SaveToFile()
        {
            var Lines = Abonents.Select(A => $"{A.Name};{A.PhoneNumber}");
            File.WriteAllLines(Path, Lines);
        }

        public static PhoneBook GetInstance()
        {
            if (Instance == null)
                Instance = new PhoneBook();
            return Instance;
        }

        /// <summary>
        /// Метод, который перебирает всех для получения полного списка
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Abonent> GetAll()
        {
            return Abonents;
        }

        /// <summary>
        /// Метод добавления пользователя с наименованием и телефоном
        /// </summary>
        /// <param name="PhoneNumber"></param>
        /// <param name="Name"></param>
        /// <returns></returns>
        public bool AddAbonent(string PhoneNumber, string Name)
        {
            if (Abonents.Any(A => A.PhoneNumber == PhoneNumber))
            {
                Console.WriteLine("Абонент с таким номером телефона уже существует.");
                return false;
            }

            var Abonent = new Abonent(PhoneNumber, Name);
            Abonents.Add(Abonent);
            SaveToFile();
            Console.WriteLine("Абонент добавлен");
            return true;
        }

        /// <summary>
        /// Метод удаления пользователя по номеру телефона
        /// </summary>
        /// <param name="PhoneNumber"></param>
        /// <returns></returns>
        public bool DelAbonent(string PhoneNumber) 
        {
            var Abonent = Abonents.FirstOrDefault(A => A.PhoneNumber == PhoneNumber);
            if (Abonent != null)
            {
                Abonents.Remove(Abonent);
                SaveToFile();
                Console.WriteLine("Абонент удалён.");
                return true;
            }

            Console.WriteLine("Абонент с таким номером телефона не найден");
            return false;
        }

        /// <summary>
        /// Метод поиска по номеру телефона. Найдёт только 1 пользователя
        /// </summary>
        /// <param name="PhoneNumber"></param>
        /// <returns></returns>
        public bool FindAbonentName(string PhoneNumber)
        {
            var Abonent = Abonents.FirstOrDefault(A => A.PhoneNumber == PhoneNumber);
            if (Abonent != null)
            {
                Console.WriteLine($"Ваш поисковый абонент: {Abonent.Name} \t {Abonent.PhoneNumber}");
                return true;
            }
            Console.WriteLine("Данный абонент с таким номером не существует");
            return false;
        }

        /// <summary>
        /// Метод поиска абонента по имени. Отобразит все совпадения
        /// </summary>
        /// <param name="Name"></param>
        /// <returns></returns>
        public bool FindAbonentPhone(string Name)
        {
            var NewAbonents = Abonents.FindAll(A => A.Name == Name);
            if (NewAbonents.Count > 0)
            {
                foreach (var Abon in NewAbonents) 
                {
                    Console.WriteLine($"Ваш поисковый абонент: {Abon.Name} \t {Abon.PhoneNumber}");
                }
                return true;
            }
            Console.WriteLine("Данный абонент с таким именем не существует");
            return false;
        }

        /// <summary>
        /// Изменяем данные по найденному индексу
        /// </summary>
        /// <param name="PhoneNumber"></param>
        public void UpdateInfo(string PhoneNumber)
        {
            var Abonent = Abonents.FirstOrDefault(A => A.PhoneNumber == PhoneNumber);
            if (Abonent != null)
            {
                int Index = Abonents.IndexOf(Abonent);
                if (Index != -1)
                {
                    bool NeedStoped = false;
                    do
                    {
                        Console.WriteLine("1. Введите для изменения имени");
                        Console.WriteLine("2. Введите для изменения номера телефона");
                        Console.WriteLine("3. Введите для изменения имени и номера телефона");
                        string ClientKey = Console.ReadLine();

                        if (ClientKey != null)
                        {
                            switch (ClientKey)
                            {
                                case "1":
                                    Console.Write("Введите новое имя для абонента: ");
                                    NeedStoped = false;
                                    do
                                    {
                                        string NewAbonName = Console.ReadLine();
                                        if (NewAbonName != null && NewAbonName != "")
                                        {
                                            Abonents[Index].Name = NewAbonName;
                                            SaveToFile();
                                            Console.WriteLine("Имя абонента изменено");
                                            NeedStoped = true;
                                        }
                                        else
                                            Console.Write("Имя не введено или пустое. Введите пожалуйста имя: ");
                                    } while (!NeedStoped);
                                    break;

                                case "2":
                                    Console.Write("Введите новый номер телефона: ");
                                    NeedStoped = false;
                                    do
                                    {
                                        string NewAbonPhone = Console.ReadLine();
                                        if (NewAbonPhone != null && NewAbonPhone != "")
                                        {
                                            Abonents[Index].PhoneNumber = NewAbonPhone;
                                            SaveToFile();
                                            Console.WriteLine("Номер изменён");
                                            NeedStoped = true;
                                        }
                                        else
                                            Console.Write("номер телефона не введен или пустой. Введите пожалуйста номер телефона: ");
                                    } while (!NeedStoped);
                                    break;

                                case "3":
                                    Console.Write("Введите новое имя для абонента");
                                    NeedStoped = false;

                                    do
                                    {
                                        string NewAbonName = Console.ReadLine();
                                        if (NewAbonName != null && NewAbonName != "")
                                        {
                                            Console.Write("Введите новый номер телефона: ");
                                            do
                                            {
                                                string NewAbonPhone = Console.ReadLine();
                                                if (NewAbonPhone != null && NewAbonPhone != "")
                                                {
                                                    Abonents[Index].Name = NewAbonName;
                                                    Abonents[Index].PhoneNumber = NewAbonPhone;
                                                    SaveToFile();
                                                    Console.WriteLine($"Новое имя: {Abonent.Name}, новый номер телефона: {Abonent.PhoneNumber}");
                                                    NeedStoped = true;
                                                }
                                                else
                                                    Console.WriteLine("номер телефона не введен или пустой");
                                            } while (!NeedStoped);
                                        }
                                        else
                                            Console.WriteLine("Имя не введено или пустое");
                                    } while (!NeedStoped);
                                    break;

                                default:
                                    Console.WriteLine("Введно некорректное значение. Выберите повторно");
                                    break;
                            }
                        }
                        else
                            Console.WriteLine("Введно некорректное значение. Выберите повторно");
 
                    }
                    while (!NeedStoped);
                }
            }
        }

        public void SetDefList()
        {
            // Создаём файл и заполняем дефолтным контентом
            using StreamWriter SW = File.AppendText(Path);
            {
                for (int I = 0; I < DefContent.GetLength(0); I++)
                    SW.Write($"{DefContent[I, 0]};{DefContent[I, 1]}\n");
            }
        }
    }
}
