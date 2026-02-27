using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control
{
    public class Client
    {
        public int Id { get; set; }
        public string Iin { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Check the work: ");
            Console.WriteLine("1. Part 1, Task 1");
            Console.WriteLine("2. Part 2, Task 1");
            Console.WriteLine("3. Part 2, Task 2");

            Console.Write("select -> ");
            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                List<Client> clients = GetAllClients();
                for (int i = 0; i < clients.Count; i++)
                {
                    Console.WriteLine($"- {clients[i].Iin} {clients[i].FullName} ({clients[i].Phone})");
                }
            }
            else if (choice == 2)
            {
                ShowClients();

            }
            else if (choice == 3)
            {
                AddClient();
            }
            else
            {
                Console.WriteLine("Error");
            }

        }

        public static string connectionString = "Server=178.89.186.221, 1434;Database=hotelatr_db;User Id=hotelatr_user_db;Password=A1d8kn&66;TrustServerCertificate=True;";
        //Part 1
        public static List<Client> GetAllClients()
        {
            SqlConnection coonection = new SqlConnection(connectionString);
            coonection.Open();

            string sql = "SELECT * FROM Clients";
            SqlCommand command = new SqlCommand(sql, coonection);
            SqlDataReader reader = command.ExecuteReader();

            List<Client> clients = new List<Client>();
            while (reader.Read())
            {
                Client client = new Client();
                client.Iin = reader["Iin"].ToString();
                client.FullName = reader["FullName"].ToString();
                client.Phone = reader["Phone"].ToString();

                clients.Add(client);
            }
            return clients;
        }

        //Part 2
        //Task 1
        public static void ShowClients()
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = connectionString;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SELECT * FROM Clients";
            cmd.Connection = conn;
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            PrintDataTable(dt);
        }
        public static void PrintDataTable(DataTable table)
        {
            foreach (DataColumn col in table.Columns)
                Console.Write(col.ColumnName + "\t");
            Console.WriteLine();

            foreach (DataRow row in table.Rows)
            {
                foreach (var cell in row.ItemArray)
                    Console.Write(cell + "\t");

                Console.WriteLine();
            }
        }
        //Task 2
        public static void AddClient()
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = connectionString;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "SELECT * FROM Clients";
            cmd.Connection = conn;
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            adapter.InsertCommand = new SqlCommand(@"
                INSERT INTO Clients (Iin, FullName, Phone,CreatedAt)
                VALUES (@Iin, @FullName, @Phone, @CreatedAt);", conn);

            adapter.InsertCommand.Parameters.Add("@Iin", SqlDbType.NVarChar, 12, "Iin");
            adapter.InsertCommand.Parameters.Add("@FullName", SqlDbType.NVarChar, 200, "FullName");
            adapter.InsertCommand.Parameters.Add("@Phone", SqlDbType.NVarChar, 20, "Phone");
            adapter.InsertCommand.Parameters.Add("@CreatedAt", SqlDbType.DateTime, 20, "CreatedAt");

            DataRow row = dt.NewRow();
            Console.Write("Enter Iin: ");
            row["Iin"] = Console.ReadLine();

            Console.Write("Enter Full Name: ");
            row["FullName"] = Console.ReadLine();

            Console.Write("Enter Phone: ");
            row["Phone"] = Console.ReadLine();

            row["CreatedAt"] = DateTime.Now;

            dt.Rows.Add(row);

            try
            {
                conn.Open();
                adapter.Update(dt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
    }
}
