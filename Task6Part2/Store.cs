using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6Part2
{
    // Shani Maroz
    // 211579263
    internal class Store
    {
        DBConnection db;
        public int FilterResult { get; set; }

        public Store()
        {
            // Initializes a new database connection
            db = new DBConnection();
        }

        // Loads the items table from the database
        public DataTable itemTable()
        {
            DataTable dt = db.ItemsTable();

            return dt;
        }

        public DataTable FilterByAbovePrice(int price)
        {
            DataTable dt = db.FilterByAbovePrice(price);
            this.FilterResult = db.FilterResult;
            return dt;
        }

        public DataTable InsertItem(Item item)
        {
            DataTable dt = db.InsertItem(item);
            return dt;
        }

        public DataTable DeleteItem(int code)
        {
            DataTable dt = db.DeleteItem(code);
            return dt;
        }

        // Sends the updated table to the database
        public void Update(DataTable table)
        {
            db.UpdateDB(table);
        }
    }
}
