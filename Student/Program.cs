Student tom = new Student("Mary");
Student mary = new Student("Tom");
Student ana = new Student("Ana");

mary.Grade = 85;
Console.WriteLine(mary.ToString());
mary.Grade = 150;
Console.WriteLine(mary.ToString());
Console.WriteLine(Student.Counter);

class Student
{
    private string name;
    private int grade;
    public static int counter;
    private int id;

    public int ID
    {
        get{return id;}
    }
    public string Name
    {
        get;
    }
    public static int Counter {get {return counter;}}
    public int Grade
    {
        get{return grade;}

        set
        {
            if (value<0 || value > 100)
            {
                Console.WriteLine("Grade given is out of range (0-100)");
            }
            else
            {
                grade=value;
            }
        }
    }
    public Student(string name)
    {
        counter++;
        id=counter;
        Name=name;
    }

    public override string ToString()
    {
        return "#"+ID+" "+name+": "+ grade;
    }

}
