using System;
using System.Data.SqlClient;

namespace adodotnetprogram
{
    internal class Program
    {
        string connectionstring = "Server=PAVANISREE\\SQLEXPRESS;Database=AdoDotNet;Trusted_Connection=True;";

        static void Main(string[] args)
        {
            Program p = new Program();

            Console.WriteLine("1.Create Table");
            Console.WriteLine("2.Insert Record");
            Console.WriteLine("3.Update Record");
            Console.WriteLine("4.Delete Record");

            Console.WriteLine("Enter your choice:");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    p.CreateTable();
                    break;

                case 2:
                    p.InsertData();
                    break;

                case 3:
                    p.UpdateData();
                    break;

                case 4:
                    p.DeleteData();
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }

            Console.ReadLine();
        }

        // CREATE TABLE
        public void CreateTable()
        {
            SqlConnection con = new SqlConnection(connectionstring);

            string query = "create table tbl_UserData(userid int primary key, username varchar(50), email varchar(50))";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();
            cmd.ExecuteNonQuery();
            Console.WriteLine("Table Created Successfully");
            con.Close();
        }

        // INSERT
        public void InsertData()
        {
            SqlConnection con = new SqlConnection(connectionstring);

            Console.WriteLine("Enter User Id:");
            int id = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Username:");
            string name = Console.ReadLine();

            Console.WriteLine("Enter Email:");
            string email = Console.ReadLine();

            string query = "insert into tbl_UserData values(" + id + ",'" + name + "','" + email + "')";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();
            cmd.ExecuteNonQuery();
            Console.WriteLine("Record Inserted Successfully");
            con.Close();
        }

        // UPDATE
        public void UpdateData()
        {
            SqlConnection con = new SqlConnection(connectionstring);

            Console.WriteLine("Enter User Id to Update:");
            int id = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter New Email:");
            string email = Console.ReadLine();

            string query = "update tbl_UserData set email='" + email + "' where userid=" + id;

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();
            cmd.ExecuteNonQuery();
            Console.WriteLine("Record Updated Successfully");
            con.Close();
        }

        // DELETE
        public void DeleteData()
        {
            SqlConnection con = new SqlConnection(connectionstring);

            Console.WriteLine("Enter User Id to Delete:");
            int id = int.Parse(Console.ReadLine());

            string query = "delete from tbl_UserData where userid=" + id;

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();
            cmd.ExecuteNonQuery();
            Console.WriteLine("Record Deleted Successfully");
            con.Close();
        }
    }
}