using System.Data;
using System.Data.Common;

namespace DemoAdo_FQ26L008
{
    public class Student
    {
        public Student(int id, string lastName, string firstName, int yearResult)
        {
            Id = id;
            LastName = lastName;
            FirstName = firstName;
            YearResult = yearResult;
        }

        public int Id { get; }
        public string LastName { get; }
        public string FirstName { get; }
        public int YearResult { get; }
    }
}
