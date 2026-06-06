using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace Task6Part2
{ 
    // Shani Maroz
    // 211579263
    internal class DBConnection
    {
        // Fields
        static string strCon = @"Data Source=SHANI\SQLEXPRESS;Initial Catalog=DBItem;Integrated Security=True;Encrypt=False";
        string strCmd;
        public int FilterResult { get; set; }

        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter adtr;
        DataSet ds;
        DataTable dt;

        public DBConnection()
        {
           con = new SqlConnection(strCon);
        }

        // Retrieves all records from the TBItem table
        public DataTable ItemsTable()
        {
            String query = "select * from TBItem";
            string table = "TBItem";
            ds = new DataSet();
            adtr = new SqlDataAdapter(query, con);
            adtr.Fill(ds, table);
            DataTable dt = ds.Tables[table];

            return dt;
        }

        // Filters items using a stored procedure
        public DataTable FilterByAbovePrice(int price)
        {
            string procName = "P_Item_By_Above_Price";
            string table = "TBItem";

            adtr = new SqlDataAdapter(procName, con);

            // execute a Stored Procedure 
            adtr.SelectCommand.CommandType = CommandType.StoredProcedure;
            // Adds the input parameter
            adtr.SelectCommand.Parameters.AddWithValue("@price", price);

            // Adds the return value
            SqlParameter parReturn = new SqlParameter();
            parReturn.Direction = ParameterDirection.ReturnValue;
            adtr.SelectCommand.Parameters.Add(parReturn); 

            ds = new DataSet();
            adtr.Fill(ds, table);

            // Saves the stored procedure's return value
            this.FilterResult = (int)parReturn.Value;

            return ds.Tables[table];
        }

        // Adds a new row with the new values to the DataTable
        public DataTable InsertItem(Item item)
        {
            try
            {
                string tableName = "TBItem";
                DataTable dt = ds.Tables[tableName];

                // Creates a new empty row
                DataRow newRow = dt.NewRow();

                // Populates the new row with the item's properties
                newRow["Code"] = item.ProductCode;    
                newRow["Name"] = item.Name;
                newRow["Price"] = item.Price;
                newRow["Description"] = item.Description;

                // Adds the populated row to the local table
                dt.Rows.Add(newRow);
                return dt;
            }
            catch 
            {
                return null;
            }            
        }

        // Deletes a row by the Code number
        public DataTable DeleteItem(int code)
        {
            try
            {
                string tableName = "TBItem";
                DataTable dt = ds.Tables[tableName];

                // Ensures the table exists
                if (dt == null || dt.Rows.Count == 0)
                {
                    return null;
                }

                // Loops through the rows to find the code
                foreach (DataRow row in dt.Rows)
                {
                    // If the row is already deleted, the loop skips it
                    if (row.RowState == DataRowState.Deleted)
                    {
                        continue;
                    }

                    // If the exact code is found
                    if ((int)row["Code"] == code)
                    {
                        row.Delete(); 
                        return dt;    
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        // Commits all local DataSet changes
        public void UpdateDB(DataTable table)
        {
            try
            {
                SqlCommandBuilder builder = new SqlCommandBuilder(adtr);

                // Pushes the changes to the sql data base
                adtr.Update(ds, "TBItem");
            }
            catch
            {
                Console.WriteLine("False");
            }
        }
    }
}
