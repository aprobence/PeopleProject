namespace PeopleProject
{
    public class PersonStatistics
    {
        public List<Person> People { private get; set; }

        public PersonStatistics(List<Person> people)
        {
            if (people == null)
            {
                throw new ArgumentNullException(nameof(people), "A people lista nem lehet null.");
            }
            People = people ?? new List<Person>();
        }

        public double GetAverageAge()
        {
            int totalAge = 0;
            foreach (var person in People)
            {
                totalAge += person.Age;
            }
            return (double)totalAge / People.Count;
        }

        public int GetNumberOfStudents()
        {
            int studentCount = 0;
            foreach (var person in People)
            {
                if (person.IsStudent)
                {
                    studentCount++;
                }
            }
            return studentCount;
        }

        public Person GetPersonWithHighestScore()
        {
            if (People.Count == 0)
            {
                return null;
            }
            Person topScorer = People[0];
            foreach (var person in People)
            {
                if (person.Score > topScorer.Score)
                {
                    topScorer = person;
                }
            }
            return topScorer;
        }

        public double GetAverageScoreOfStudents()
        {
            int totalScore = 0;
            int studentCount = 0;
            foreach (var person in People)
            {
                if (person.IsStudent)
                {
                    totalScore += person.Score;
                    studentCount++;
                }
            }
            if (studentCount == 0 || totalScore == 0)
            {
                return 0;
            }
            return (double)totalScore / studentCount;
        }

        public Person GetOldestStudent()
        {
            Person oldestStudent = null;
            foreach (var person in People)
            {
                if (person.IsStudent)
                {
                    if (oldestStudent == null || person.Age > oldestStudent.Age)
                    {
                        oldestStudent = person;
                    }
                }
                
            }
            return oldestStudent;
        }

        public bool IsAnyoneFailing()
        {
            foreach (var person in People)
            {
                if (person.Score < 40)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
