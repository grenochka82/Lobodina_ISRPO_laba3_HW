//1
//enum TrafficLight { Red, Yellow, Green }
//class Program
//{
//    static void Main()
//    {
//        TrafficLight current = TrafficLight.Green;
//        TrafficLight next = GetNextLight(current);
//        Console.WriteLine($"После {current} будет {next}");
//    }
//    static TrafficLight GetNextLight(TrafficLight current)
//    {
//        return current switch
//        {
//            TrafficLight.Red => TrafficLight.Yellow,
//            TrafficLight.Yellow => TrafficLight.Green,
//            TrafficLight.Green => TrafficLight.Red,
//            _ => TrafficLight.Red
//        };
//    }
//}
//2
//enum OrderStatus { New, Processing, Shipped, Delivered }

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine(CanCancelOrder(OrderStatus.New)); 
//        Console.WriteLine(CanCancelOrder(OrderStatus.Processing)); 
//        Console.WriteLine(CanCancelOrder(OrderStatus.Shipped)); 
//        Console.WriteLine(CanCancelOrder(OrderStatus.Delivered)); 
//    }

//    static bool CanCancelOrder(OrderStatus status)
//    {
//        return status == OrderStatus.New || status == OrderStatus.Processing;
//    }
//}
//3
//class Program
//{
//    static void Main()
//    {
//        for (int i = 10; i >= 1; i--)
//        {
//            Console.WriteLine(i);
//        }
//    }
//}
//4
//class Program
//{
//    static void Main()
//    {
//        for (int i = 1; i <= 10; i++)
//        {
//            Console.WriteLine($"5 × {i} = {5 * i}");
//        }
//    }
//}
//5
//class Program
//{
//    static void Main()
//    {
//        for (int i = 0; i < 10; i++)
//        {
//            Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
//        }
//    }
//}
//6
//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите натуральное число n: ");
//        int n = int.Parse(Console.ReadLine()!);
//        for (int i = 0; i <= n; i++)
//        {
//            Console.WriteLine($"Квадрат числа {i} равен {i * i}");
//        }
//    }
//}
//7
//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введите предложение: ");
//        string sentence = Console.ReadLine()!;
//        Console.Write("Введите количество повторений: ");
//        int count = int.Parse(Console.ReadLine()!);
//        for (int i = 0; i < count; i++)
//        {
//            Console.WriteLine(sentence);
//        }
//    }
//}
//8
//class Program
//{
//    static void Main()
//    {
//        bool allEven = true;
//        for (int i = 0; i < 10; i++)
//        {
//            Console.Write($"Введите число {i + 1}: ");
//            int number = int.Parse(Console.ReadLine()!);
//            if (number % 2 != 0)
//            {
//                allEven = false;
//            }
//        }
//        Console.WriteLine(allEven ? "YES" : "NO");
//    }
//}
//9
//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("Добро пожаловать на стрельбище!");
//        Console.WriteLine("Введите 'Стоп', чтобы завершить стрельбу.");

//        int shotCount = 0;

//        for (; ; )
//        {
//            Console.Write("Нажмите Enter для выстрела: ");
//            string input = Console.ReadLine() ?? "";

//            if (input.ToLower() == "стоп")
//            {
//                break;
//            }

//            Console.WriteLine("Выстрел совершен.");
//            shotCount++;
//        }

//        Console.WriteLine($"Стрельба завершена.");
//        Console.WriteLine($"Израсходовано боеприпасов: {shotCount}");
//    }
//}