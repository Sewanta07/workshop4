namespace workshop4
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            // Student
            Student s1 = new Student();
            s1.name = "Sewanta Luitel";
            s1.age = 20;
            s1.course = "BSc CSIT";

            Student s2 = new Student();
            s2.name = "Youtube";
            s2.age = 19;
            s2.course = "BCA";

            Console.WriteLine("----- Student 1 -----");
            Console.WriteLine("Name: " + s1.name);
            Console.WriteLine("Age: " + s1.age);
            Console.WriteLine("Course: " + s1.course);

            Console.WriteLine("----- Student 2 -----");
            Console.WriteLine("Name: " + s2.name);
            Console.WriteLine("Age: " + s2.age);
            Console.WriteLine("Course: " + s2.course);

            Console.WriteLine("College Name: " + Student.collegeName);

            // Calculator
            Calculator calc = new Calculator();

            calc.PrintWelcome();

            int sum = calc.Add(5, 3);
            int product1 = calc.Multiply(4, 2);
            int product2 = calc.Multiply(7);

            Console.WriteLine("Addition: " + sum);
            Console.WriteLine("Multiplication 1: " + product1);
            Console.WriteLine("Multiplication 2 (default parameter): " + product2);

            // Parameter
            ParameterDemo demo = new ParameterDemo();

            int value = 5;
            demo.Increase(ref value);
            Console.WriteLine("Increased Value: " + value);

            string fullName;
            demo.GetFullName(out fullName);
            Console.WriteLine("Full Name: " + fullName);

            int total = demo.SumAll(5, 10, 15, 20);
            Console.WriteLine("Sum of All: " + total);


            //Player
            Player p1 = new Player();

            Player p2 = new Player("Aayush", 5, 100);

            Console.WriteLine("Player 1:");
            Console.WriteLine("Name: " + p1.playerName);
            Console.WriteLine("Level: " + p1.level);
            Console.WriteLine("Health: " + p1.health);

            Console.WriteLine("Player 2:");
            Console.WriteLine("Name: " + p2.playerName);
            Console.WriteLine("Level: " + p2.level);
            Console.WriteLine("Health: " + p2.health);


            //book
            Console.Write("Enter a day: ");
            string day = Console.ReadLine().Trim();

            DayType type;

            if (day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                day.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
            {
                type = DayType.Weekend;
            }
            else
            {
                type = DayType.Weekday;
            }

            Console.WriteLine("It is: " + type);

            Book book1 = new Book("The Secret", "Rhonda Byrne", 500);

            Book book2 = book1 with { title = "Rich Dad Poor Dad", price = 700 };

            Console.WriteLine("Book 1: " + book1);

            var (t, a, p) = book2;
            Console.WriteLine("Book 2 Details:");
            Console.WriteLine("Title: " + t);
            Console.WriteLine("Author: " + a);
            Console.WriteLine("Price: " + p);
            Console.ReadLine();

            // 

            Console.Write("Enter obtained marks: ");
            string inputMarks = Console.ReadLine();

            Console.Write("Enter total marks: ");
            string inputTotal = Console.ReadLine();

            int marks;
            int total;

            if (!int.TryParse(inputMarks, out marks))
            {
                Console.WriteLine("Invalid input for marks");
                return;
            }

            if (!int.TryParse(inputTotal, out total))
            {
                Console.WriteLine("Invalid input for total");
                return;
            }

            // BREAKPOINT #1 (Before calculation)
            double percentage = marks / total * 100;

            // BREAKPOINT #2 (After calculation)
            Console.WriteLine("Percentage: " + percentage);
        }
    }
}
