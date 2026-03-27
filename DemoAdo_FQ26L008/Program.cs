using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;
using Tools.Databases;

namespace DemoAdo_FQ26L008
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DbSlide;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();
            //Valeur Scalaire
            //using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
            //{
            //    sqlCommand.CommandText = "SELECT COUNT(*) FROM student;";

            //    int nbrEtudiant = (int)sqlCommand.ExecuteScalar();
            //    Console.WriteLine($"Nombre d'étudiant : {nbrEtudiant}");
            //}

            //Valeur Tabulaire
            //using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
            //{
            //    sqlCommand.CommandText = "SELECT student_id, last_name, first_name, year_result FROM student;";

            IEnumerable<Student> students = sqlConnection.ExecuteReader("SELECT student_id, last_name, first_name, year_result FROM student;", dr => dr.ToStudent());

            foreach(Student student in students)
                Console.WriteLine($"{student.Id} : {student.FirstName} {student.LastName} ({student.YearResult})");
            
        //}

        //Ordre DML (INSERT, UPDATE, DELETE) utilisation classique
        //using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
        //{
        //    sqlCommand.CommandText = "INSERT INTO section (section_id, section_name) values (1410, '.NET Cybersecu');";

        //    int rowCount = sqlCommand.ExecuteNonQuery();

        //    Console.WriteLine($"Nombre de ligne affectée {rowCount}");                
        //}

        //Produit produit = new Produit("Coca 33cl", 1.2);

        //using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
        //{
        //    sqlCommand.CommandText = $"INSERT INTO produit (Nom, Prix) OUTPUT inserted.id VALUES (@Nom, @Prix);";
        //    sqlCommand.Parameters.AddWithValue("Nom", produit.Nom);
        //    sqlCommand.Parameters.AddWithValue("Prix", produit.Prix);

        //    produit.Id = (int)sqlCommand.ExecuteScalar();

        //    Console.WriteLine($"Produit Id : {produit.Id} - {produit.Nom}");
        //}

        //Produit produit = new Produit("Fanta 33cl", 1.2);

        //    int? id = (int?)sqlConnection.ExecuteScalar("INSERT INTO produit (Nom, Prix) OUTPUT inserted.id VALUES (@Nom, @Prix);", parameters: new { produit.Nom, produit.Prix });

        //    if (id.HasValue)
        //    {
        //        Console.WriteLine($"Id : {id.Value}");
        //    }



            //using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
            //{
            //    sqlCommand.CommandText = $"INSERT INTO produit (Nom, Prix) VALUES (@Nom, @Prix);";
            //    sqlCommand.Parameters.AddWithValue("Nom", produit.Nom);
            //    sqlCommand.Parameters.AddWithValue("Prix", produit.Prix);

            //    int rows = sqlCommand.ExecuteNonQuery();

            //    Console.WriteLine($"Lignes : {rows}");
            //}

            //Valeur Tabulaire
            //using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
            //{
            //    string email = "toto@test.be' OR 1 = 1; DROP DATABASE Demo; --";
            //    string passwd = "test1234";


            //    using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            //    if (sqlDataReader.Read())
            //    {
            //        Console.WriteLine("J'ai un utilisateur");
            //    }
            //    else
            //    {
            //        Console.WriteLine("ou pas...");
            //    }
            //}

            //EXEC DamienLaMalediction @Years = -6, @Months = 6, @Days=6;

            //using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
            //{
            //    sqlCommand.CommandText = "DamienLaMalediction";
            //    sqlCommand.CommandType = CommandType.StoredProcedure;
            //    sqlCommand.Parameters.AddWithValue("Years", 6);
            //    sqlCommand.Parameters.AddWithValue("Months", 6);
            //    sqlCommand.Parameters.AddWithValue("Days", 6);

            //    DateTime computedDate = (DateTime)sqlCommand.ExecuteScalar();
            //    Console.WriteLine($"Date calculée : {computedDate:D}");
            //}
        }
    }

    class Produit
    {
        public int Id { get; internal set; }
        public string Nom { get; }
        public double Prix { get; }

        public Produit(string nom, double prix)
        {
            Nom = nom;
            Prix = prix;
        }

    }
}
