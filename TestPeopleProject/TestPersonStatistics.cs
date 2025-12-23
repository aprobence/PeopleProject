using NUnit.Framework;
using PeopleProject;
using System.Collections.Generic;

namespace TestPeopleProject
{
    public class TestPersonStatistics
    {
        // 1. LISTA
        private List<Person> people1 = new List<Person>
        {
            new Person(1, "Gipsz Jakab", 20, true, 75),
            new Person(2, "Teszt Elek", 22, true, 35),
            new Person(3, "Kovács István", 30, false, 60)
        };

        // 2. LISTA
        private List<Person> people2 = new List<Person>
        {
            new Person(1, "Anna", 19, true, 90),
            new Person(2, "Béla", 25, true, 80),
            new Person(3, "Cecil", 40, false, 30),
            new Person(4, "Dénes", 35, false, 70)
        };

        // 3. LISTA
        private List<Person> peopleEmpty = new List<Person>();

        // --- GetAverageAge Tesztek ---

        [Test]
        public void GetAverageAge_List1()
        {
            PersonStatistics statistics = new PersonStatistics(people1);
            // (20 + 22 + 30) / 3 = 24
            Assert.That(statistics.GetAverageAge(), Is.EqualTo(24.0));
        }

        [Test]
        public void GetAverageAge_List2()
        {
            PersonStatistics statistics = new PersonStatistics(people2);
            // (19 + 25 + 40 + 35) / 4 = 29.75
            Assert.That(statistics.GetAverageAge(), Is.EqualTo(29.75));
        }

        [Test]
        public void GetAverageAge_ListEmpty()
        {
            PersonStatistics statistics = new PersonStatistics(peopleEmpty);
            Assert.That(statistics.GetAverageAge(), Is.NaN);
        }

        // --- GetNumberOfStudents Tesztek ---

        [Test]
        public void GetNumberOfStudents_List1()
        {
            PersonStatistics statistics = new PersonStatistics(people1);
            Assert.That(statistics.GetNumberOfStudents(), Is.EqualTo(2));
        }

        [Test]
        public void GetNumberOfStudents_List2()
        {
            PersonStatistics statistics = new PersonStatistics(people2);
            Assert.That(statistics.GetNumberOfStudents(), Is.EqualTo(2));
        }

        [Test]
        public void GetNumberOfStudents_ListEmpty()
        {
            PersonStatistics statistics = new PersonStatistics(peopleEmpty);
            Assert.That(statistics.GetNumberOfStudents(), Is.EqualTo(0));
        }

        // --- GetPersonWithHighestScore Tesztek ---

        [Test]
        public void GetPersonWithHighestScore_List1()
        {
            PersonStatistics statistics = new PersonStatistics(people1);
            Assert.That(statistics.GetPersonWithHighestScore().Name, Is.EqualTo("Gipsz Jakab"));
        }

        [Test]
        public void GetPersonWithHighestScore_List2()
        {
            PersonStatistics statistics = new PersonStatistics(people2);
            Assert.That(statistics.GetPersonWithHighestScore().Name, Is.EqualTo("Anna"));
        }

        [Test]
        public void GetPersonWithHighestScore_ListEmpty()
        {
            PersonStatistics statistics = new PersonStatistics(peopleEmpty);
            Assert.That(statistics.GetPersonWithHighestScore(), Is.Null);
        }

        // --- GetAverageScoreOfStudents Tesztek ---

        [Test]
        public void GetAverageScoreOfStudents_List1()
        {
            PersonStatistics statistics = new PersonStatistics(people1);
            // (75 + 35) / 2 = 55
            Assert.That(statistics.GetAverageScoreOfStudents(), Is.EqualTo(55.0));
        }

        [Test]
        public void GetAverageScoreOfStudents_List2()
        {
            PersonStatistics statistics = new PersonStatistics(people2);
            // (90 + 80) / 2 = 85
            Assert.That(statistics.GetAverageScoreOfStudents(), Is.EqualTo(85.0));
        }

        [Test]
        public void GetAverageScoreOfStudents_ListEmpty()
        {
            PersonStatistics statistics = new PersonStatistics(peopleEmpty);
            Assert.That(statistics.GetAverageScoreOfStudents(), Is.EqualTo(0));
        }

        // --- GetOldestStudent Tesztek ---

        [Test]
        public void GetOldestStudent_List1()
        {
            PersonStatistics statistics = new PersonStatistics(people1);
            Assert.That(statistics.GetOldestStudent().Name, Is.EqualTo("Teszt Elek"));
        }

        [Test]
        public void GetOldestStudent_List2()
        {
            PersonStatistics statistics = new PersonStatistics(people2);
            Assert.That(statistics.GetOldestStudent().Name, Is.EqualTo("Béla"));
        }

        [Test]
        public void GetOldestStudent_ListEmpty()
        {
            PersonStatistics statistics = new PersonStatistics(peopleEmpty);
            Assert.That(statistics.GetOldestStudent(), Is.Null);
        }

        // --- IsAnyoneFailing Tesztek ---

        [Test]
        public void IsAnyoneFailing_List1()
        {
            PersonStatistics statistics = new PersonStatistics(people1);
            Assert.That(statistics.IsAnyoneFailing(), Is.True);
        }

        [Test]
        public void IsAnyoneFailing_List2()
        {
            PersonStatistics statistics = new PersonStatistics(people2);
            Assert.That(statistics.IsAnyoneFailing(), Is.True);
        }

        [Test]
        public void IsAnyoneFailing_ListEmpty()
        {
            PersonStatistics statistics = new PersonStatistics(peopleEmpty);
            Assert.That(statistics.IsAnyoneFailing(), Is.False);
        }
    }
}