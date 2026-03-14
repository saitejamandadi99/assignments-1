namespace ConstructorOverLoading
{

    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Birthday { get; set; }

        //constructor with different parameters providing flexibilty on initializing objects
        public Student()
        {
            Name = "Unknown";
            Age = 0;
            Birthday = "00-00-0000";
        }

        public Student(string name)
        {
            Name = name;
            Age = 0;
            Birthday = "00-00-0000";
        }

        public Student(string name, int age, string birthday)
        {
            Name = name;
            Age = age;
            Birthday = birthday;
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Birthday: {Birthday}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Student s1 = new Student();
            Student s2 = new Student("jhon");
            Student s3 = new Student("Alice", 20, "2004");
            s1.DisplayInfo();
            s2.DisplayInfo();
            s3.DisplayInfo();
        }
    }
}
