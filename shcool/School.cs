using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace shcool
{
    public class School
    {
        public List<Student> diakok { get; set; }
        public School(List<Student> iskola = null)
        {
            diakok = iskola;
            if (iskola == null)
                diakok = new List<Student>();
        }


        public bool FireStudent(string name)
        {
            foreach (Student item in diakok)
            {
                if (name == item.name)
                {
                    diakok.Remove(item);
                    return true;
                }
            }
            return false;
           
        }

        public void HireStudent(string name, int birthYear, string gender)
        {
            diakok.Add(new Student(name, birthYear,gender));
        }

        public void HireStudent(Student oneStudent)
        {
            diakok.Add(oneStudent);
        }

        public int CountStudents()
        {
            return diakok.Count;
        }



    }
}
