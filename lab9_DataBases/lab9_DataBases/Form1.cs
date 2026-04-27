using Microsoft.Data.SqlClient;
using System.Configuration;

namespace lab9_DataBases
{
    public partial class Form1 : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
        }

        private void CreateDatabase(string sqlQuery)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("create database " + sqlQuery, connection);
                command.ExecuteNonQuery();
            }
        }

        private void AddColumn(string tableName, string columnName, string type)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("alter table " + tableName + " add " + columnName + " " + type, connection);
                command.ExecuteNonQuery();
            }
        }

        private void DeleteColumn(string tableName, string columnName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("alter table " + tableName + " drop column " + columnName, connection);
                command.ExecuteNonQuery();
            }
        }

        private void AddTl (string tableName, string IDname)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand("CREATE TABLE [" + tableName + "] (" + IDname + " INT IDENTITY(1,1) PRIMARY KEY)", connection);
                command.ExecuteNonQuery();
            }
        }

        private void Delcolumn_Click(object sender, EventArgs e) => DeleteColumn(textBoxTable.Text, textBoxCol.Text);

        private void Addcolumn_Click(object sender, EventArgs e) => AddColumn(textBoxTable.Text, textBoxCol.Text, textBoxDT.Text);

        private void createdb_Click(object sender, EventArgs e) => CreateDatabase(textBoxdb.Text);

        private void AddTable_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxCol.Text))
            {
                MessageBox.Show("Нужно ввести имя столбца для Primary Key!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AddTl(textBoxTable.Text, textBoxCol.Text);
        }
    }
}
