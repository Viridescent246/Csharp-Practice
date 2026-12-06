static string[] LoadList(Dictionary<string,  int[]> gradeList, string[] titles)
{
    string[] lines = File.ReadAllLines("grades.csv");

    titles = lines[0].Split(',');
    string[] splits;
    
    foreach(var row in lines)
    {
        int[] num = new int[3];
        
        if (row == lines[0])
        {
            
        }
        else
        {
            splits = row.Split(',');
            if (splits.Length != 4)
            {
                Console.WriteLine("This record does not have the required fields only, this record will be left out of the report");
            }
            else
            {
                if (!int.TryParse(splits[1], out num[0]) || !int.TryParse(splits[2], out num[1]) || !int.TryParse(splits[3], out num[2]))
                {
                    Console.WriteLine("This record has invalid input, this record will be left out of the report");
                }
                else
                {
                    gradeList.Add(splits[0], num);
                }
            }
        }
        
    }

    return titles;
}

static void CalcStudentAverage(Dictionary<string,  int[]> gradeList, Dictionary<string, double> averageList)
{
    foreach(var row in gradeList)
    {
        double sum = row.Value[0]+row.Value[1]+row.Value[2];
        averageList.Add(row.Key, sum/row.Value.Length);
    }
}
static double CalcClassAverage(Dictionary<string,  int[]> gradeList)
{
    double sum=0;
    int count=0;
    foreach(var row in gradeList)
    {
        for(int i=0; i<row.Value.Length; i++)
        {
            sum= sum + row.Value[i];
            count++;
        }
    }

    double average = sum/count;
    return average;
}
static void PrintReport(Dictionary<string,  int[]> gradeList, string[] titles, Dictionary<string, double> averageList)
{
    Console.Write($"{titles[0]}\t\t");
    for (int i=1; i<titles.Length; i++)
    {
        Console.Write($"{titles[i]}    ");
    }
    Console.Write("Average\n");
    foreach(var row in gradeList)
    {
        Console.Write($"{row.Key, -12} {row.Value[0], 6}    {row.Value[1], 8}    {row.Value[2], 6}    {averageList[row.Key], 8:F1}\n");
    }
    double classAvg = CalcClassAverage(gradeList);
    Dictionary<string, double> topStudent = GetTopStudent(averageList);
    Console.WriteLine($"\nClass Average: {classAvg, 1:F1}");
    foreach(var row in topStudent)
    {
        Console.WriteLine($"Top student: {row.Key} ({row.Value, 0:F1})");
    }
}

static Dictionary<string,double> GetTopStudent(Dictionary<string, double> averageList)
{
    string topStudentName="";
    double highestMark=0;
    Dictionary<string,double> topStudent= new Dictionary<string, double>();

    foreach(var row in averageList)
    {
        if (row.Value >= highestMark)
        {
            topStudentName=row.Key;
            highestMark= row.Value;
        }
    }
    topStudent.Add(topStudentName, highestMark);
    return topStudent;


}
Dictionary<string,  int[]> gradeList = new Dictionary<string, int[]>();
string[] titles = new string[4];
Dictionary<string, double> averageList = new Dictionary<string, double>();


if (!File.Exists("grades.csv"))
    {
        Console.WriteLine("The grades.csv fikle doesnt  not exist!");
    }
else
    {
        titles = LoadList(gradeList, titles);
        CalcStudentAverage(gradeList, averageList);
        PrintReport(gradeList,titles,averageList);
    }
