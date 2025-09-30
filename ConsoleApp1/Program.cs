namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            // i used all in part 2
            #endregion
            #region Part02

            #region Question1
            Console.WriteLine("Days of the week:");
            foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
            {
                Console.WriteLine(day);
            }
            #endregion
            #region Question2
            Person[] person = new Person[3];
            person[0] = new Person { Name = "Ahmed", Age = 30 };
            person[1] = new Person { Name = "Mohamed", Age = 25 };
            person[2] = new Person { Name = "Ali", Age = 28 };
            foreach (Person p in person)
            {
                Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");
            }
            #endregion
            #region Question3
            Console.Write("Enter a season name (Spring, Summer, Autumn, Winter): ");
            Seas_on season;
            bool isParsed;
            isParsed = Enum.TryParse(Console.ReadLine(), out season);
            if (isParsed)
            {
                switch (season)
                {
                    case Seas_on.spring:
                        Console.WriteLine("spring march to may.");
                        break;
                    case Seas_on.summer:
                        Console.WriteLine("summer june to august.");
                        break;
                    case Seas_on.autumn:
                        Console.WriteLine("autumn September to November.");
                        break;
                    case Seas_on.winter:
                        Console.WriteLine("winter December to February.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid season.");
            }
            #endregion
            #region question4
            Permissions userPermission = Permissions.Read | Permissions.Write;
            Console.WriteLine("Initial Permissions: " + userPermission);
            userPermission |= Permissions.Execute;
            Console.WriteLine("After Adding Execute: " + userPermission);
            userPermission ^= Permissions.Execute;
            Console.WriteLine("After Removing Write: " + userPermission);
            if ((userPermission & Permissions.Read) == Permissions.Read)
            {
                Console.WriteLine("Read permission is set.");
            }
            else
            {
                Console.WriteLine("Read permission is not set.");
            }

            if ((userPermission & Permissions.Write) == Permissions.Write)
            {
                Console.WriteLine("Write permission is exist.");
            }
            else
            {
                Console.WriteLine("Write permission is not exist.");
            }
            #endregion
            #region Question5
            Console.WriteLine("Enter a Color (Red, Green, Blue): ");
            Colors color;
            bool isparsed;
            isparsed = Enum.TryParse(Console.ReadLine(), out color);
            if (isparsed)
            {
                Console.WriteLine($"You selected: {color}");
                Console.WriteLine($"{color} is Primary Color");
            }
            else
            {
                Console.WriteLine("This color is not a primary color.");
            }
            #endregion
            #region Question6
            Console.Write("Enter X for Point 1: ");
            double.TryParse(Console.ReadLine(), out double x1);
            Console.Write("Enter Y for Point 1: ");
            double.TryParse(Console.ReadLine(), out double y1);
            Point p1 = new Point(x1, y1);
            Console.Write("Enter X for Point 2: ");
            double.TryParse(Console.ReadLine(), out double x2);
            Console.Write("Enter Y for Point 2: ");
            double.TryParse(Console.ReadLine(), out double y2);
            Point p2 = new Point(x2, y2);
            double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
            Console.WriteLine($"Distance between points: {distance}");
            #endregion
            #region Question7
            Person[] people = new Person[3];

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter details for person {i + 1}:");
                Console.Write("Name: ");
                string? name = Console.ReadLine();
                Console.Write("Age: ");
                int.TryParse(Console.ReadLine(), out int age);

                people[i] = new Person(name, age);
            }
            Person oldest = people[0];
            for (int i = 1; i < people.Length; i++)
            {
                if (people[i].Age > oldest.Age)
                {
                    oldest = people[i];
                }
            }
            Console.WriteLine($"The oldest person is {oldest.Name} with age {oldest.Age}.");
            #endregion


            #endregion
        }
    }
}
