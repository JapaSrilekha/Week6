using System;
using System.Data;
using System.Data.SqlClient;

class Program
{
    static void Main(string[] args)
    {
        string connStr = "Server=YOUR_SERVER_NAME;Database=ProductsDB;Trusted_Connection=True;TrustServerCertificate=True;";
        while (true)
        {
            Console.WriteLine("\n1. Insert");
            Console.WriteLine("2. View");
            Console.WriteLine("3. Update");
            Console.WriteLine("4. Delete");
            Console.WriteLine("5. Exit");

            Console.Write("Enter choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            SqlConnection conn = new SqlConnection(connStr);

            // INSERT
            if (choice == 1)
            {
                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Category: ");
                string category = Console.ReadLine();

                Console.Write("Enter Price: ");
                decimal price = Convert.ToDecimal(Console.ReadLine());

                SqlCommand cmd = new SqlCommand("sp_InsertProduct", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p1 = new SqlParameter("@ProductName", SqlDbType.VarChar);
                p1.Value = name;

                SqlParameter p2 = new SqlParameter("@Category", SqlDbType.VarChar);
                p2.Value = category;

                SqlParameter p3 = new SqlParameter("@Price", SqlDbType.Decimal);
                p3.Value = price;

                cmd.Parameters.Add(p1);
                cmd.Parameters.Add(p2);
                cmd.Parameters.Add(p3);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                Console.WriteLine("Inserted Successfully");
            }

            // VIEW
            else if (choice == 2)
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllProducts", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                Console.WriteLine("\nID | Name | Category | Price");
                while (dr.Read())
                {
                    Console.WriteLine(
                        dr["ProductId"] + " | " +
                        dr["ProductName"] + " | " +
                        dr["Category"] + " | " +
                        dr["Price"]);
                }

                conn.Close();
            }

            // UPDATE
            else if (choice == 3)
            {
                Console.Write("Enter ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter New Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter New Category: ");
                string category = Console.ReadLine();

                Console.Write("Enter New Price: ");
                decimal price = Convert.ToDecimal(Console.ReadLine());

                SqlCommand cmd = new SqlCommand("sp_UpdateProduct", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@ProductId", id));
                cmd.Parameters.Add(new SqlParameter("@ProductName", name));
                cmd.Parameters.Add(new SqlParameter("@Category", category));
                cmd.Parameters.Add(new SqlParameter("@Price", price));

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                Console.WriteLine("Updated Successfully");
            }

            // DELETE
            else if (choice == 4)
            {
                Console.Write("Enter ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                SqlCommand cmd = new SqlCommand("sp_DeleteProduct", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@ProductId", id));

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                Console.WriteLine("Deleted Successfully");
            }

            else if (choice == 5)
            {
                break;
            }

            else
            {
                Console.WriteLine("Invalid Choice");
            }
        }
    }
}