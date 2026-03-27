using System.Data;

namespace DemoAdo_FQ26L008
{
    public static class Mapper
    {
        extension(IDataRecord record)
        {
            public Student ToStudent()
            {
                return new Student((int)record["student_id"], (string)record["last_name"], (string)record["first_name"], (int)record["year_result"]);
            }
        }
    }
}
