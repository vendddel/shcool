using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shcool
{
    public class Student
    { 
        public string name { get; set; }
        public int birthYear { get; set; }
        public string gender { get; set; }

        public Student(string[] data)
        {
            if (data.Length == 3)
            {
                name = data[0];
                birthYear = int.Parse(data[1].Trim('.'));
                gender = data[2];
            }
        }

        public Student(string name, int birthYear, string gender)
        {
            name = name;
            birthYear = birthYear;
            gender = gender;
        }



        public override string ToString()
        {
            return $"Name: {name}, Birth Year: {birthYear}, Gender: {gender}";
        }


    }
}
