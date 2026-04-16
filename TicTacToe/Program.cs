namespace TicTacToe
{
    internal class Program
    {
        // Глобальные переменные
        static string[] GameField = new string[9];
        static string[] Players = ["0", "X"];
        static bool[] SelectedCell = new bool[9];
        //История ходов в список строковый
        static List<string> MovingHistory = new List<string>();

        static void Main(string[] args)
        {
            // Всегда зануляем индексы и шаги
            int CurrentPlayerIndex = 0;
            int MoveCount = 0;
            bool IsValid = false;

            // Приветствие
            WriteInfo("Добро пожаловать в игру крестики - нолики");

            // Инициализация игрового поля
            for (int I = 0; I < GameField.Length; I += 3) 
            {
                // Отрисовка
                WriteInfo("-------");
                WriteInfo($"|{I + 1}|{I + 2}|{I + 3}|");
                SelectedCell[I] = false;
            }
            WriteInfo("-------");
            WriteInfo("Для продолжения нажмите любую клавишу");
            Console.ReadKey();

            while (true) 
            {
                int Cell;
                Console.Clear();
                PrintGameField();
                PrintHistory();
                Console.WriteLine($"Ходит игрок {Players[CurrentPlayerIndex]}. Введите номер ячейки (1-9):");

                do
                {
                    IsValid = false;
                    string Input = Console.ReadLine();

                    if (int.TryParse(Input, out Cell))
                    {
                        // Сверяем что ввели в цифрах после преобразования в int
                        if (Cell >= 1 && Cell <= 9)
                        {
                            // Если элемент ещё не выбирался, то вернём успех.
                            if (!SelectedCell[Cell - 1])
                                IsValid = true;
                            else
                                WriteInfo("Эта ячейка уже занята. Попробуйте другую");
                        }
                        else
                            WriteInfo("Неверный номер. Введите число от 1 до 9");
                    }
                    else
                        WriteInfo("Некорректный ввод. Попробуйте снова");

                } while (!IsValid);

                // Должны запомнить что ввели в ячейку
                GameField[Cell - 1] = Players[CurrentPlayerIndex];
                SelectedCell[Cell - 1] = true;
                MoveCount++;
                MovingHistory.Add($"Игрок {Players[CurrentPlayerIndex]} выбрал ячейку {Cell}");

                // Проверка на то, что кто-то из игроков выиграл
                if (CheckWin())
                {
                    Console.Clear();
                    PrintGameField();
                    PrintHistory();
                    WriteInfo($"Поздравляем! Игрок {Players[CurrentPlayerIndex]} победил!");
                    break;
                }

                // проверка на ничью
                if (MoveCount == 9)
                {
                    Console.Clear();
                    PrintGameField();
                    PrintHistory();
                    WriteInfo("Ничья!");
                    break;
                }

                // Передаём ход
                if (CurrentPlayerIndex == 0)
                    CurrentPlayerIndex = 1;
                else
                    CurrentPlayerIndex = 0;
            }
        }

        // Чтобы не писать лишнее
        static void WriteInfo(string IncomingString) 
        {
            Console.WriteLine(IncomingString);
        }

        static bool CheckWin()
        {
            // Объявляем массив с выигрышными комбинациями
            int[,] Lines = new int[,]
            {
                {0,1,2},
                {3,4,5},
                {6,7,8},
                {0,3,6},
                {1,4,7},
                {2,5,8},
                {0,4,8},
                {2,4,6}

            };

            // Топаем по кол-ву строк
            // Т.к. у нас 3 значения, которые надо сравнивать, сделаем 3 отдельных переменных
            for (int I = 0; I < Lines.GetLength(0); I++)
            {
                int First = Lines[I, 0];
                int Second = Lines[I, 1];
                int Third = Lines[I, 2];

                if (GameField[First] != null &&
                    GameField[First] == GameField[Second] &&
                    GameField[Second] == GameField[Third])
                {
                    return true;
                }
            }

            return false;
        }

        static void PrintHistory()
        {
            WriteInfo("История ходов:");
            foreach (var MoveText in MovingHistory)
            {
                WriteInfo(MoveText);
            }
        }

        // Формируем поле с новыми данными
        static void PrintGameField()
        {
            string A;
            string B;
            string C;

            for (int I = 0; I < GameField.Length; I += 3)
            {
                WriteInfo("-------");

                // Чтобы сделать подсветку, не ломая текущее добавлен ещё один цикл
                // по каждому символу
                for (int J = 0; J < 3; J++)
                {
                    string Value;
                    int Index = I + J;
                    Console.Write("|");
                    if (GameField[Index] == null)
                        Value = (Index + 1).ToString();
                    else
                        Value = GameField[Index];

                    if (Value == "0")
                        Console.ForegroundColor = ConsoleColor.Red;
                    else
                    if (Value == "X")
                        Console.ForegroundColor = ConsoleColor.Blue;
                    else
                        Console.ResetColor();
                    Console.Write($"{Value}");
                    Console.ResetColor();
                }
                WriteInfo("|");
            }
            WriteInfo("-------");
        }
    }
}
