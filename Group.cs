using System;
namespace DemoMiniProject1
{
	public class Group
	{
        private int _counters;
        private int _no;
        public int No
        {
            get
            {
                if (_no == 0)
                {
                    _counters++;
                    _no = _counters;
                }
                return _no;
            }
        }
        private Student[] students;

        public Group(Student[] students)
        {
            this.students = students;
        }

        public void AddStudent(Student student)
        {

            for (int i = 0; i < students.Length; i++)
            {
                if (students[i] == null)
                {
                    students[i] = student;
                    return;
                }
                Console.WriteLine("is fail");
            }
            
        }
        public void GetAllStudents()
        {
            foreach(var student in students)
            {
                if (student != null)
                {
                    ShowInfo();
                }
            }
        }
        

        private void ShowInfo()
        {
            throw new NotImplementedException();
        }

        public void Sort()
        {
            Student[] copy= new Student[students.Length];
            for(int i = 0; i < students.Length; i++)
            {
                copy[i] = students[i];
            }
            for(int i = 0; i < copy.Length-1; i++)
            {
                for(int j = i + 1; j < copy.Length; j++)
                {
                    if (copy[i] > copy[j])
                    {
                        Student temp = copy[i];
                        copy[i] = copy[j];
                        temp = copy[j];
                    }
                    
                }
            }

        }
	}
}

