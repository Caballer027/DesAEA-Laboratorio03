using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        // Cambia el nombre del servidor si es necesario
        private string connectionString =
            "Server=LAB411-005\\SQLEXPRESS;Database=Tecsup2023DB;Trusted_Connection=True;Encrypt=False;";

        public MainWindow()
        {
            InitializeComponent();
            LoadStudents(); // Cargar registros al abrir
        }

        private void LoadStudents(string filter = "")
        {
            List<Student> students = new List<Student>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT ProductId, Name, Price FROM Students";
                    if (!string.IsNullOrEmpty(filter))
                        query += " WHERE Name LIKE @filter";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(filter))
                            cmd.Parameters.AddWithValue("@filter", "%" + filter + "%");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                students.Add(new Student
                                {
                                    ProductId = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Price = reader.GetDecimal(2)
                                });
                            }
                        }
                    }
                }

                dgStudents.ItemsSource = students;

                if (students.Count == 0)
                    MessageBox.Show("No se encontraron estudiantes con ese nombre.",
                                    "Información", MessageBoxButton.OK,
                                    MessageBoxImage.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error de conexión: {ex.Message}",
                                "Error", MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadStudents(txtSearch.Text);
        }
    }

    // Clase modelo para los registros
    public class Student
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}