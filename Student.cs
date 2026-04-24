using System;

[AttributeUsage(AttributeTargets.Class)]
class StudentInfoAttribute : Attribute
{
    public string Description { get; set; }

    public StudentInfoAttribute(string description)
    {
        Description = description;
    }
}

[StudentInfo("Student entity class")]
class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Marks { get; set; }

    public Student(int id, string name, int marks)
    {
        Id = id;
        Name = name;
        Marks = marks;
    }

    public override string ToString()
    {
        return $"{Id},{Name},{Marks}";
    }
}