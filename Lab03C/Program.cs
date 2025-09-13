using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Lab03C
{
    class Program
    {
        static string connectionString =
            "Server=localhost;Database=Tecsup2023DB;Trusted_Connection=True;";

        static void Main(string[] args)
        {
            Console.WriteLine("=== LISTA DE ESTUDIANTES - DataTable ===");
            DataTable dt = GetStudentsDataTable();
            foreach (DataRow row in dt.Rows)
                Console.WriteLine($"{row["ProductId"]} - {row["Name"]} - {row["Price"]}");

            Console.WriteLine("\n=== LISTA DE ESTUDIANTES - List<Student> ===");
            List<Student> list = GetStudentsList();
            foreach (var s in list)
                Console.WriteLine($"{s.ProductId} - {s.Name} - {s.Price}");

            Console.ReadLine();
        }

        // Modo desconectado con DataTable
        static DataTable GetStudentsDataTable()
        {
            DataTable table = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", conn);
                da.Fill(table);
            }
            return table;
        }

        // Modo conectado con lista de objetos
        static List<Student> GetStudentsList()
        {
            var list = new List<Student>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Students", conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Student
                    {
                        ProductId = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Price = reader.GetDecimal(2)
                    });
                }
            }
            return list;
        }
    }
}
