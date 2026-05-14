using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public sealed class ImmutableRectangle
{
    public int X { get; }
    public int Y { get; }
    public int Width { get; }
    public int Height { get; }

    public ImmutableRectangle(int x, int y, int width, int height)
    {
        if (x < 0 || y < 0)
        {
            throw new ArgumentException("Координати не можуть бути від'ємними.");
        }

        if (width < 2 || height < 2)
        {
            throw new ArgumentException("Ширина і висота прямокутника повинні бути не менше 2.");
        }

        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public ImmutableRectangle MoveTo(int newX, int newY)
    {
        return new ImmutableRectangle(newX, newY, Width, Height);
    }

    public override string ToString()
    {
        return $"X = {X}, Y = {Y}, Width = {Width}, Height = {Height}";
    }
}

public sealed class RectangleHistory
{
    private readonly List<ImmutableRectangle> _rectangles = new();

    public IReadOnlyList<ImmutableRectangle> Rectangles => _rectangles;
    public int Count => _rectangles.Count;

    public void Add(ImmutableRectangle rectangle)
    {
        if (rectangle == null)
        {
            throw new ArgumentNullException(nameof(rectangle));
        }

        _rectangles.Add(rectangle);
    }

    public ImmutableRectangle CreateMovedCopy(int index, int newX, int newY)
    {
        if (index < 0 || index >= _rectangles.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Невірний номер прямокутника.");
        }

        ImmutableRectangle movedRectangle = _rectangles[index].MoveTo(newX, newY);
        _rectangles.Add(movedRectangle);
        return movedRectangle;
    }

    public void PrintAll()
    {
        if (_rectangles.Count == 0)
        {
            Console.WriteLine("У системі ще немає прямокутників.");
            return;
        }

        Console.WriteLine("\nСписок усіх створених прямокутників:");
        for (int i = 0; i < _rectangles.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_rectangles[i]}");
        }
    }

    public void Update()
    {
        Console.WriteLine("\nОновлення екрану. Промальовуються всі створені прямокутники:");
        PrintAll();

        if (_rectangles.Count == 0)
        {
            return;
        }

        ConsoleRectangleRenderer renderer = new ConsoleRectangleRenderer(_rectangles);
        renderer.Draw();
    }
}

public sealed class ConsoleRectangleRenderer
{
    private readonly IReadOnlyList<ImmutableRectangle> _rectangles;

    public ConsoleRectangleRenderer(IReadOnlyList<ImmutableRectangle> rectangles)
    {
        _rectangles = rectangles;
    }

    public void Draw()
    {
        int canvasWidth = _rectangles.Max(r => r.X + r.Width) + 2;
        int canvasHeight = _rectangles.Max(r => r.Y + r.Height) + 2;

        char[,] canvas = new char[canvasHeight, canvasWidth];

        for (int y = 0; y < canvasHeight; y++)
        {
            for (int x = 0; x < canvasWidth; x++)
            {
                canvas[y, x] = ' ';
            }
        }

        for (int i = 0; i < _rectangles.Count; i++)
        {
            DrawRectangle(canvas, _rectangles[i], GetSymbol(i));
        }

        Console.WriteLine();
        for (int y = 0; y < canvasHeight; y++)
        {
            StringBuilder line = new StringBuilder();

            for (int x = 0; x < canvasWidth; x++)
            {
                line.Append(canvas[y, x]);
            }

            Console.WriteLine(line.ToString());
        }

        Console.WriteLine("\nПозначення прямокутників:");
        for (int i = 0; i < _rectangles.Count; i++)
        {
            Console.WriteLine($"{GetSymbol(i)} -> прямокутник №{i + 1}");
        }
    }

    private static void DrawRectangle(char[,] canvas, ImmutableRectangle rectangle, char symbol)
    {
        int left = rectangle.X;
        int top = rectangle.Y;
        int right = rectangle.X + rectangle.Width - 1;
        int bottom = rectangle.Y + rectangle.Height - 1;

        for (int x = left; x <= right; x++)
        {
            canvas[top, x] = symbol;
            canvas[bottom, x] = symbol;
        }

        for (int y = top; y <= bottom; y++)
        {
            canvas[y, left] = symbol;
            canvas[y, right] = symbol;
        }
    }

    private static char GetSymbol(int index)
    {
        const string symbols = "123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        return symbols[index % symbols.Length];
    }
}

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        RectangleHistory history = new RectangleHistory();

        while (true)
        {
            PrintMenu();
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateRectangle(history);
                    break;

                case "2":
                    MoveRectangle(history);
                    break;

                case "3":
                    history.PrintAll();
                    break;

                case "4":
                    history.Update();
                    break;

                case "0":
                    Console.WriteLine("Роботу програми завершено.");
                    return;

                default:
                    Console.WriteLine("Невірний пункт меню.");
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("\nМЕНЮ");
        Console.WriteLine("1 - Створити прямокутник");
        Console.WriteLine("2 - Змінити координати прямокутника");
        Console.WriteLine("3 - Переглянути всі створені прямокутники");
        Console.WriteLine("4 - Оновити та промалювати всі прямокутники");
        Console.WriteLine("0 - Вихід");
        Console.Write("Оберіть дію: ");
    }

    private static void CreateRectangle(RectangleHistory history)
    {
        int x = ReadInt("Введіть X: ", 0);
        int y = ReadInt("Введіть Y: ", 0);
        int width = ReadInt("Введіть ширину: ", 2);
        int height = ReadInt("Введіть висоту: ", 2);

        ImmutableRectangle rectangle = new ImmutableRectangle(x, y, width, height);
        history.Add(rectangle);

        Console.WriteLine("Прямокутник створено та збережено в системі.");
    }

    private static void MoveRectangle(RectangleHistory history)
    {
        if (history.Count == 0)
        {
            Console.WriteLine("Спочатку потрібно створити хоча б один прямокутник.");
            return;
        }

        history.PrintAll();
        int index = ReadInt("Оберіть номер прямокутника для переміщення: ", 1, history.Count) - 1;
        int newX = ReadInt("Введіть нову координату X: ", 0);
        int newY = ReadInt("Введіть нову координату Y: ", 0);

        ImmutableRectangle newRectangle = history.CreateMovedCopy(index, newX, newY);

        Console.WriteLine("Створено новий прямокутник з новими координатами.");
        Console.WriteLine($"Новий об'єкт: {newRectangle}");
        Console.WriteLine("Попередній прямокутник не змінено, він залишився в історії.");
    }

    private static int ReadInt(string message, int minValue, int? maxValue = null)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value))
            {
                bool minOk = value >= minValue;
                bool maxOk = !maxValue.HasValue || value <= maxValue.Value;

                if (minOk && maxOk)
                {
                    return value;
                }
            }

            if (maxValue.HasValue)
            {
                Console.WriteLine($"Введіть ціле число в межах від {minValue} до {maxValue.Value}.");
            }
            else
            {
                Console.WriteLine($"Введіть ціле число, яке не менше {minValue}.");
            }
        }
    }
}
