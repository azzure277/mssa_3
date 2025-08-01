namespace mssa_3._3
{
    public abstract class Shape
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;

        public abstract double CalculateArea();
    }

    public class Circle : Shape
    {
        public double Radius { get; set; } 

        public override double CalculateArea() 
        {
            return Math.PI * Radius * Radius;
        }
    }

    public class Square : Shape
    {
        public double Side { get; set; } 

        public override double CalculateArea() 
        {
            return Side * Side;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Select shape:"); 
            Console.WriteLine("1. Circle");
            Console.WriteLine("2. Square");
            Console.Write("Enter choice (1 or 2): ");
            var choice = Console.ReadLine(); 

            Shape shape;
            if (choice == "1")
            {
                shape = new Circle();
                shape.Name = "Circle";
                Console.Write("Enter Id: ");
                shape.Id = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Enter Color: ");
                shape.Color = Console.ReadLine() ?? "";
                Console.Write("Enter Radius: ");
                ((Circle)shape).Radius = double.Parse(Console.ReadLine() ?? "0");
            }
            else if (choice == "2")
            {
                shape = new Square();
                shape.Name = "Square";
                Console.Write("Enter Id: ");
                shape.Id = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Enter Color: ");
                shape.Color = Console.ReadLine() ?? "";
                Console.Write("Enter Side: ");
                ((Square)shape).Side = double.Parse(Console.ReadLine() ?? "0"); 
            }
            else
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            Console.WriteLine($"Shape: {shape.Name}");
            Console.WriteLine($"Id: {shape.Id}");
            Console.WriteLine($"Color: {shape.Color}");
            Console.WriteLine($"Area: {shape.CalculateArea()}");
        }
    }
}
