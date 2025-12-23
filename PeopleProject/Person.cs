using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeopleProject
{
    public class Person
    {
        public Person(int id, string name, int age, bool isStudent, int score)
        {
            Id = id;
            Name = name;
            Age = age;
            IsStudent = isStudent;
            Score = score;

        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public bool IsStudent { get; set; }
        public int Score { get; set; }
    }
}
