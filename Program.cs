namespace DemoMiniProject1;

class Program
{

    static void Main(string[] args)
    {
        Student student1 = new Student("Jalya","Hesenli",90);
        Student student2 = new Student( "Hesen", "Hesenov", 78);
        Student student3 = new Student( "Ayhan", "Mamedov", 89);
        Student student4 = new Student("Aydan", "Mamedova", 79);
        student1.ShowInfo();
        student2.ShowInfo();
        student3.ShowInfo();
        student4.ShowInfo();

        //int i = 0;
        //Group group = new Group(new Student[i]);
        //group.AddStudent(student1);
        //group.AddStudent(student2);
        //group.AddStudent(student3);
        //group.AddStudent(student4);

        //Group gr1 = new Group(new Student[i]);
        //group.GetAllStudents();
        //group.Sort();
        
        
    }
}

