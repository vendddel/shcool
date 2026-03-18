using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shcool
{
    public class FileManager
    {
        public static School Readfile(string fileName)
        {
            School school = new();
            try
            {
                List<Student> students = new List<Student>();
                foreach (string line in File.ReadAllLines(fileName,Encoding.UTF8).Skip(1))
                {
                    string[] temp = line.Split(";");
                    if(temp.Length == 3)
                    {
                        students.Add(new Student(temp));
                    }
                }
                school = new School(students);
            }
            catch (Exception ERROR)
            {

                Console.WriteLine(ERROR.Message); ;
            }
            return school;
        }
    }
}
