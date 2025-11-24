using System.Data.SqlClient;
using System.Text;
using System.Data.SqlTypes;
using System.Data;
namespace ConsoleApp2
{
    internal class Program
    {
        static public int addProduct(string connectionString)
        {
            string Name;
            string Category_Id;
            string Price;  
            string Description;
            string Image_URL;
            Console.WriteLine("insert prod name");
            Name = Console.ReadLine();
            Console.WriteLine("insert prod category id");
            Category_Id = Console.ReadLine();
            Console.WriteLine("insert prod price");
            Price = Console.ReadLine();
            Console.WriteLine("insert prod description");
            Description = Console.ReadLine();
            Console.WriteLine("insert prod image url");
            Image_URL = Console.ReadLine();
            string sql = "INSERT INTO Category (Name,Category_Id,Price,Description,Image_URL) " + "VALUES (@Name,@Category_Id,@Price,@Description,@Image_URL)";


            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = Name;
                cmd.Parameters.Add("@Category_Id", SqlDbType.VarChar).Value = Category_Id.Cast<int>;
                cmd.Parameters.Add("@Price", SqlDbType.VarChar).Value = Price.Cast<int>;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description;
                cmd.Parameters.Add("@Image_URL", SqlDbType.VarChar).Value = Image_URL;
                cn.Open();
                int rows = cmd.ExecuteNonQuery();
                cn.Close();
                return rows;

            }
        }
        static public void readProduct(string connectionString)
        {

            string sql = "SELECT * FROM Product";
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(sql, cn);
                try
                {
                    cn.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine("\t{0}\t{1}\t{2}\t{3}\t{4}\t{5}", reader[0], reader[1]);

                    }
                    cn.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        static public int addCategory( string connectionString)
        {
            string Name;
            Console.WriteLine("insert prod name");
            Name=Console.ReadLine();
            string sql = "INSERT INTO Category (Name) VALUES (@Name)";

               
                
            using(SqlConnection cn=new SqlConnection(connectionString) )
            using (SqlCommand  cmd  = new SqlCommand(sql,cn))
            {
                cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = Name;
                cn.Open();  
                int rows=cmd.ExecuteNonQuery();
                cn.Close();
                return rows;

            }
        }
        static public void readCategory(string connectionString)
        {

            string sql = "SELECT * FROM Category";
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
               SqlCommand command=new SqlCommand(sql,cn);
                try
                {
                    cn.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine("\t{0}\t{1}", reader[0], reader[1]);

                    }
                    cn.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        static void Main(string[] args)
        {
            string c = "Data Source=SRV2\\PUPILS;Initial Catalog=myDB;Integrated Security=True";
            Console.WriteLine("Hello, World!");
            bool flag = true;
            while (flag)
            {
                Console.WriteLine("to continu?");
                string res = Console.ReadLine();
                if (res == "y")
                {
                    addCategory(c);
                }
                else
                {
                    flag = false;
                }

            }
            readCategory(c);
             flag = true;
            while (flag)
            {
                Console.WriteLine("to continu?");
                string res = Console.ReadLine();
                if (res == "y")
                {
                    addProduct(c);
                }
                else
                {
                    flag = false;
                }

            }
            readProduct(c);

        }

    }
}
