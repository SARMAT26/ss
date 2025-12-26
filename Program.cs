using System;
using System.Collections.Generic;
using System.Text;


enum Stage
{
    Elementary,   
    Secondary,    
    Higher        
}


class Student
{
    private static char nextLetter = 'A';
    private static Random rnd = new Random();

    public string FIO { get; set; }
    public int Grade { get; set; }
    public double Performance { get; set; }
    public Stage Stage { get; set; }

   
    public Student()
    {
        FIO = nextLetter.ToString();
        nextLetter++;

        Grade = rnd.Next(1, 12);
        Performance = Math.Round(rnd.NextDouble() * 5, 1);

        UpdateStage();
    }

   
    public Student(string fio, int grade, double performance)
    {
        FIO = fio;
        Grade = grade;
        Performance = performance;
        UpdateStage();
    }

   
    public void Pass()
    {
        Grade++;
        UpdateStage();
    }

    private void UpdateStage()
    {
        if (Grade <= 4)
            Stage = Stage.Elementary;
        else if (Grade <= 8)
            Stage = Stage.Secondary;
        else
            Stage = Stage.Higher;
    }

    private string StageToString()
    {
        if (Stage == Stage.Elementary) return "младшая школа";
        if (Stage == Stage.Secondary) return "средняя школа";
        return "старшая школа";
    }

    public override string ToString()
    {
        return $"{FIO}, {StageToString()}, {Grade} класс, {Performance} балла";
    }
}


class NameComparer : IComparer<Student>
{
    public int Compare(Student x, Student y)
    {
        return string.Compare(x.FIO, y.FIO);
    }
}


class GradeComparer : IComparer<Student>
{
    public int Compare(Student x, Student y)
    {
        int c = x.Grade.CompareTo(y.Grade);
        if (c != 0) return c;
        return string.Compare(x.FIO, y.FIO);
    }
}

class PerformanceComparer : IComparer<Student>
{
    public int Compare(Student x, Student y)
    {
        int c = x.Grade.CompareTo(y.Grade);
        if (c != 0) return c;

        c = y.Performance.CompareTo(x.Performance);
        if (c != 0) return c;

        return string.Compare(x.FIO, y.FIO);
    }
}
class StageComparer : IComparer<Student>
{
    public int Compare(Student x, Student y)
    {
        int c = x.Stage.CompareTo(y.Stage);
        if (c != 0) return c;

        c = y.Performance.CompareTo(x.Performance);
        if (c != 0) return c;

        return string.Compare(x.FIO, y.FIO);
    }
}

class School
{
    public string Name { get; set; }
    private List<Student> students = new List<Student>();

    public School(string name)
    {
        Name = name;
    }

    public void Add(Student s)
    {
        students.Add(s);
    }

    public void Sort(IComparer<Student> comparer)
    {
        students.Sort(comparer);
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < students.Count; i++)
        {
            sb.AppendLine($"{i + 1}. {students[i]}");
        }
        return sb.ToString();
    }
}
class Program
{
    static void Main(string[] args)
    {
        Student studA = new Student();
        Student studB = new Student();
        Student studBagaev = new Student("Багаев Аслан", 4, 4);
        Student studAbaev = new Student("Абаев Георгий", 4, 3.4);
        Student studAtaev = new Student("Атаев Сослан", 4, 3);

        School school = new School("ФизМат");

        school.Add(studB);
        school.Add(studBagaev);
        school.Add(studAbaev);
        school.Add(studA);
        school.Add(studAtaev);

        Console.WriteLine("Исходный список");
        Console.WriteLine(school);

        school.Sort(new StageComparer());
        Console.WriteLine("Сортировка по уровню образования");
        Console.WriteLine(school);

        school.Sort(new NameComparer());
        Console.WriteLine("Сортировка по алфавиту");
        Console.WriteLine(school);
    }
}

