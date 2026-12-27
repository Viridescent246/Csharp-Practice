List<Shape> shapes = new List<Shape>();
shapes.Add(new Circle(1));
shapes.Add(new Rectangle(3, 4));
shapes.Add(new Triangle(6, 4));

foreach (Shape shape in shapes)
{
    Console.WriteLine($"{shape.Name}: {shape.Area():F2}");
}

class Shape
{
    public string Name { get; }

    public Shape(string name)
    {
        Name = name;
    }

    public virtual double Area()
    {
        return 0;
    }
}

class Circle : Shape
{
    private double radius;

    public Circle(double radius) : base("Circle")
    {
        this.radius = radius;
    }

    public override double Area()
    {
        return Math.PI * radius * radius;
    }
}

class Rectangle : Shape
{
    private double width;
    private double height;

    public Rectangle(double width, double height) : base("Rectangle")
    {
        this.width = width;
        this.height = height;
    }

    public override double Area()
    {
        return width * height;
    }
}

class Triangle: Shape
{
    private double height;
    private double baseLength;
    public Triangle(double height, double baseLength): base("Triangle")
    {
        this.height=height;
        this.baseLength=baseLength;
    }

    public override double Area()
    {
        return 0.5*baseLength*height;
    }
}