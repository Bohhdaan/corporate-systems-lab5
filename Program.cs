using System;

class Program
{
    static void Main(string[] args)
    {
        // дві колекції
        StudentCollection collection1 =
            new StudentCollection("Collection1");

        StudentCollection collection2 =
            new StudentCollection("Collection2");

        // journal1 підписаний лише на першу колекцію
        Journal journal1 = new Journal();

        collection1.StudentCountChanged +=
            journal1.OnStudentCountChanged;

        collection1.StudentReferenceChanged +=
            journal1.OnStudentReferenceChanged;

        // journal2 підписаний на обидві колекції
        Journal journal2 = new Journal();

        collection1.StudentCountChanged +=
            journal2.OnStudentCountChanged;

        collection1.StudentReferenceChanged +=
            journal2.OnStudentReferenceChanged;

        collection2.StudentCountChanged +=
            journal2.OnStudentCountChanged;

        collection2.StudentReferenceChanged +=
            journal2.OnStudentReferenceChanged;

        Console.WriteLine("=== Додавання елементів ===\n");

        // додавання стандартних студентів
        collection1.AddDefaults();

        Student s1 = new Student(
            new Person(
                "Bohdan",
                "Iliuk",
                new DateTime(2006, 3, 25)
            ),
            Education.Master,
            311
        );

        s1.AddExams(
            new Exam(
                "Math",
                5,
                new DateTime(2025, 5, 10)
            )
        );

        Student s2 = new Student(
            new Person(
                "Anna",
                "Petrenko",
                new DateTime(2005, 5, 5)
            ),
            Education.Master,
            312
        );

        s2.AddExams(
            new Exam(
                "Physics",
                4,
                new DateTime(2025, 5, 14)
            )
        );

        collection1.AddStudents(s1, s2);

        Student s3 = new Student(
            new Person(
                "Dmytro",
                "Zinchenko",
                new DateTime(2005, 11, 25)
            ),
            Education.Bachelor,
            215
        );

        s3.AddExams(
            new Exam(
                "Math",
                3,
                new DateTime(2025, 5, 10)
            )
        );

        Student s4 = new Student(
            new Person(
                "Yulia",
                "Bondarenko",
                new DateTime(2004, 8, 10)
            ),
            Education.Bachelor,
            216
        );

        s4.AddExams(
            new Exam(
                "Chemistry",
                5,
                new DateTime(2025, 5, 15)
            )
        );

        collection2.AddStudents(s3, s4);

        Console.WriteLine("=== Видалення елементів ===\n");

        collection1.Remove(0);
        collection1.Remove(0);

        collection2.Remove(0);

        Console.WriteLine("=== Зміна посилань ===\n");

        // зміна через індексатор
        Student newStudent1 = new Student(
            new Person(
                "Nazar",
                "Kravchenko",
                new DateTime(2005, 2, 14)
            ),
            Education.Master,
            401
        );

        newStudent1.AddExams(
            new Exam(
                "Math",
                5,
                new DateTime(2025, 5, 10)
            )
        );

        collection1[0] = newStudent1;

        Student newStudent2 = new Student(
            new Person(
                "Oksana",
                "Sydorenko",
                new DateTime(2004, 6, 20)
            ),
            Education.Bachelor,
            501
        );

        newStudent2.AddExams(
            new Exam(
                "Biology",
                4,
                new DateTime(2025, 5, 11)
            )
        );

        collection2[0] = newStudent2;

        Console.WriteLine(
            "=== Journal1 (лише Collection1) ===\n"
        );

        Console.WriteLine(journal1.ToString());

        Console.WriteLine(
            "=== Journal2 (обидві колекції) ===\n"
        );

        Console.WriteLine(journal2.ToString());
    }
}