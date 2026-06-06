using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Task6Part1
{
    // Shani Maroz
    // 211579263
    internal class DBConnection
    {
        // Fields
        string strCon = @"Data Source=SHANI\SQLEXPRESS;Initial Catalog=DBItem;Integrated Security=True;Encrypt=False";
        string strCmd;

        SqlConnection con;  
        SqlCommand cmd;
        SqlDataReader reader;

        // Ctor
        public DBConnection()
        {
            // Initializes the database connection
            con = new SqlConnection(strCon);
        }

        public string ReadItemTable()
        {
            string res = "";

            try
            {
                con.Open();
                strCmd = @"select * from TBItem";
                cmd = new SqlCommand(strCmd, con);

                // Executes the query and reads the rows
                reader = cmd.ExecuteReader();

                // Loops through the result set
                while (reader.Read())
                {
                    // Parses the database row into an Item object
                    Item i = new Item(int.Parse(reader["Code"].ToString()), reader["Name"].ToString(), reader["Description"].ToString(), int.Parse(reader["Price"].ToString()));
                    res += i.ToString() + "\n"; 
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                // Ensures the connection is closed
                if (con  != null)
                {
                    con.Close();
                }
            }

            return res;
        }

        public int AddItemToDB(Item item)
        {
            int rest = 0;

            try
            {
                con.Open();
                cmd = new SqlCommand(
                    " INSERT INTO TBItem(Name, Description, Price)" +
                    " VALUES(@Name, @Description, @Price)", con);

                cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = item.Name;
                cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = item.Description;
                cmd.Parameters.Add("@Price", SqlDbType.Int).Value = item.Price;

                // Executes the insert command
                rest = cmd.ExecuteNonQuery();
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                if (con != null)
                {
                    con.Close();              
                }
            }
            return rest;
        }
        public int DeleteItemFromDB(int ProductCode)
        {
            int rest = 0;           

            try
            {
                con.Open();
                cmd = new SqlCommand(
                " DELETE FROM TBItem WHERE Code = @Code ", con);
                cmd.Parameters.AddWithValue("@Code", ProductCode);

                // Executes the delete command
                rest = cmd.ExecuteNonQuery();
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                if (con != null)
                {
                    con.Close();
                }
            }
            return rest;
        }
    }
}
