using System;
using System.Collections.Generic;
using System.Linq;

public class StudentCollection
{
    private List<Student> students;

    public string CollectionName { get; set; }

    // подія при додаванні або видаленні елемента
    public event StudentListHandler? StudentCountChanged;

    // подія при зміні посилання через індексатор
    public event StudentListHandler? StudentReferenceChanged;

    public StudentCollection(string name = "StudentCollection")
    {
        students = new List<Student>();
        CollectionName = name;
    }

    // індексатор
    public Student this[int index]
    {
        get
        {
            if (index < 0 || index >= students.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return students[index];
        }

        set
        {
            if (index < 0 || index >= students.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            students[index] = value;

            StudentReferenceChanged?.Invoke(
                this,
                new StudentListHandlerEventArgs(
                    CollectionName,
                    $"Reference changed at index {index}",
                    value
                )
            );
        }
    }

    public void AddDefaults()
    {
        Student s1 = new Student(
            new Person("Olena", "Kovalenko", new DateTime(2002, 3, 15)),
            Education.Bachelor,
            201
        );

        Student s2 = new Student(
            new Person("Ivan", "Melnyk", new DateTime(2001, 7, 22)),
            Education.Master,
            301
        );

        Student s3 = new Student(
            new Person("Maria", "Shevchenko", new DateTime(2003, 1, 5)),
            Education.Bachelor,
            202
        );

        students.Add(s1);

        StudentCountChanged?.Invoke(
            this,
            new StudentListHandlerEventArgs(
                CollectionName,
                "Added default student",
                s1
            )
        );

        students.Add(s2);

        StudentCountChanged?.Invoke(
            this,
            new StudentListHandlerEventArgs(
                CollectionName,
                "Added default student",
                s2
            )
        );

        students.Add(s3);

        StudentCountChanged?.Invoke(
            this,
            new StudentListHandlerEventArgs(
                CollectionName,
                "Added default student",
                s3
            )
        );
    }

    public void AddStudents(params Student[] newStudents)
    {
        foreach (Student student in newStudents)
        {
            students.Add(student);

            StudentCountChanged?.Invoke(
                this,
                new StudentListHandlerEventArgs(
                    CollectionName,
                    "Added student",
                    student
                )
            );
        }
    }

    // видалення елемента за індексом
    public bool Remove(int j)
    {
        if (j < 0 || j >= students.Count)
            return false;

        Student removedStudent = students[j];

        students.RemoveAt(j);

        StudentCountChanged?.Invoke(
            this,
            new StudentListHandlerEventArgs(
                CollectionName,
                $"Removed student at index {j}",
                removedStudent
            )
        );

        return true;
    }

    public double MaxAverageMark
    {
        get
        {
            if (students.Count == 0)
                return 0;

            return students.Max(s => s.AverageMark);
        }
    }

    public IEnumerable<Student> MasterStudents
    {
        get => students.Where(s => s.Education == Education.Master);
    }

    public List<Student> AverageMarkGroup(double value)
    {
        return students
            .GroupBy(s => s.AverageMark)
            .Where(group => group.Key == value)
            .SelectMany(group => group)
            .ToList();
    }

    public IEnumerable<IGrouping<double, Student>> GroupedByAverageMark()
    {
        return students.GroupBy(s => s.AverageMark);
    }

    public void SortBySurname()
    {
        students.Sort();
    }

    public void SortByBirthDate()
    {
        Person.BirthDateComparer comparer =
            new Person.BirthDateComparer();

        students.Sort((x, y) =>
            comparer.Compare(x.Person, y.Person));
    }

    public void SortByAverageMark()
    {
        students.Sort(new StudentAverageMarkComparer());
    }

    public override string ToString()
    {
        string result = "";

        foreach (Student student in students)
        {
            result += student.ToString() + "\n\n";
        }

        return result;
    }

    public string ToShortString()
    {
        string result = $"Collection '{CollectionName}':\n";

        foreach (Student student in students)
        {
            result += student.ToShortString() +
                      $"\nTests: {student.Tests.Count}, " +
                      $"Exams: {student.Exams.Count}\n\n";
        }

        return result;
    }
}