namespace Lab_3___Lepilkin_Maksim___ISP_232
{
    enum TrafficLight { Red, Yellow, Green }
    enum OrderStatus { New, Processing, Shipped, Delivered}
    internal class Program
    {
        static void Main(string[] args)
        {
            //for (int i = 0; i < 10; i++)
            //{
            //    Console.WriteLine(i);
            //}

            //int i = 10;
            //do
            //{
            //    Console.WriteLine(i);
            //    i--;
            //}
            //while (i > 0);

            //int i = 10;
            //while (i > 0)
            //{
            //    Console.WriteLine(i);
            //    i--;
            //}

            //foreach (char i in "Hello world")
            //{
            //    Console.WriteLine(i);
            //}

            //for (int i = 0; i < 9;  i++)
            //{
            //    if (i == 5)
            //        break;
            //    Console.WriteLine(i); 
            //}

            //for (int i = 1; i <= 1; i++)
            //{
            //    for (int j = 1; j <= 10; j++)
            //    {
            //        Console.WriteLine($"{i * j} \t");
            //    }
            //    Console.WriteLine();
            //}

            //var times = Enum.GetValues(typeof(TimeOfDay));
            //var heroes = Enum.GetValues(typeof(Hero));
            //for (int i = 0; i < times.Length; i++)
            //{
            //    TimeOfDay time = (TimeOfDay)times.GetValue(i);
            //    Console.WriteLine($"\nВремя сейчас: {time}");
            //    for (int j = 0; j < heroes.Length; j++)
            //    {
            //        Hero h = (Hero)heroes.GetValue(j);
            //        Console.Write($"{h} - ");
            //        switch (time)
            //        {
            //            case TimeOfDay.Утро:
            //                Console.WriteLine(h switch
            //                {
            //                    Hero.Воин => "делает зарядку с мечом",
            //                    Hero.Маг => "заваривает зелья",
            //                    Hero.Вор => "крадётся по базару",
            //                    _ => "ничего не делает"
            //                });
            //                break;
            //        }
            //    }
            //}

            //DayOfWeek today = DayOfWeek.Friday;
            //Console.WriteLine(today);

            //TaskPriority priority = TaskPriority.High;
            //Console.WriteLine((int)priority);
            //DayOfWeek day = DayOfWeek.Saturday;
            //switch (day)
            //{
            //    case DayOfWeek.Saturday:
            //    case DayOfWeek.Sunday:
            //        Console.WriteLine("Выходной! ");
            //        break;
            //    default:
            //        Console.WriteLine("Будний день.");
            //        break;
            //}

            // задание 1
            //TrafficLight now = TrafficLight.Green;
            //TrafficLight next;
            //if (now == TrafficLight.Green)
            //{
            //    next = TrafficLight.Red;
            //}
            //else if (now == TrafficLight.Green)
            //{
            //    next = TrafficLight.Yellow;
            //}
            //else
            //{
            //    next = TrafficLight.Red;
            //}
            //Console.WriteLine("Текущий цвет светофора: " + now);
            //Console.WriteLine("Следующий цвет светофора: " + next);

            // задание 2
            //Console.WriteLine("Выберите статус заказа:");
            //Console.WriteLine("1 - New");
            //Console.WriteLine("2 - Processing");
            //Console.WriteLine("3 - Shipped");
            //Console.WriteLine("4 - Delivered");
            //int inp = int.Parse(Console.ReadLine());
            //OrderStatus now;
            //if (inp == 1)
            //{
            //    now = OrderStatus.New;
            //    Console.WriteLine($"Статус заказа: " + now);
            //    Console.WriteLine("Заказ можно отменить");
            //}
            //else if (inp == 2)
            //{
            //    now = OrderStatus.Processing;
            //    Console.WriteLine($"Статус заказа: " + now);
            //    Console.WriteLine("Заказ можно отменить");
            //}
            //else if (inp == 3)
            //{
            //    now = OrderStatus.Shipped;
            //    Console.WriteLine($"Статус заказа: " + now);
            //    Console.WriteLine("Заказ нельзя отменить");
            //}
            //else if (inp == 4)
            //{
            //    now = OrderStatus.Delivered;
            //    Console.WriteLine($"Статус заказа: " + now);
            //    Console.WriteLine("Заказ нельзя отменить");
            //}

            // задание 3
            //for (int i = 10; ; i--)
            //{
            //    Console.WriteLine(i);
            //    if (i == 1)
            //        break;
            //}

            // задание 4
            //for (int i = 0; i < 10; i++)
            //{
            //    Console.WriteLine($"5 x {i + 1} = {5 * (i + 1)}");
            //}

            // задание 5
            //for (int i = 0; i < 10; i++)
            //{
            //    Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
            //}

            // задание 6
            //int n = int.Parse(Console.ReadLine());
            //for (int i = 0; i < n; i++)
            //{
            //    Console.WriteLine($"Квадрат числа {i + 1} равен {Math.Pow(i+1,2)}");
            //}

            // задание 7
            //int tries = int.Parse(Console.ReadLine());
            //string pr = Console.ReadLine();
            //for (int i = 0; i < tries; i++)
            //{
            //    Console.WriteLine(pr);
            //}

            // задание 8
            //for (int i = 0; i < 10; i++)
            //{
            //    int num = int.Parse(Console.ReadLine());
            //    if (num % 2 == 0)
            //    {
            //        Console.WriteLine("YES");
            //    }
            //    else
            //    {
            //        Console.WriteLine("NO");
            //    }
            //}

            // задание 9
            //Console.WriteLine("Добро пожаловать на стрельбище");
            //Console.WriteLine("Введите 'Стоп', чтобы завершить стрельбу.");
            //int s = 0;
            //for (int i =0; ; i++)
            //{
            //    Console.Write("Нажмите Enter для выстрела: ");
            //    string shoot = Console.ReadLine();
            //    if (shoot == "Стоп")
            //        break;
            //    s += 1;
            //    Console.WriteLine("Выстрел совершен.");
            //}
            //Console.WriteLine("Стрельба завершена");
            //Console.WriteLine($"Израсходовано боеприпасов: {s}");
        }
    }
}
