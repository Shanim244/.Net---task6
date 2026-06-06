using System.Data;
using Microsoft.Data.SqlClient;

namespace Task6Part2
{
    public partial class Form1 : Form
    {
        Store s = new Store();
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Loads all data from the database
            dvgItem.DataSource = s.itemTable();
        }

        private void dvgItem_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensures the click is on a valid row
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dvgItem.Rows[e.RowIndex];
                // Saves the exact code that was clicked
                string clickedCode = row.Cells["Code"].Value.ToString();
                // Shows the code in the tbCode
                tbCode.Text = clickedCode;
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {

            try
            {
                int priceLimit = int.Parse(tbAboveThePrice.Text);

                // Calls the filter function and saves the filtered table
                DataTable filteredTable = s.FilterByAbovePrice(priceLimit);
                dvgItem.DataSource = filteredTable;

                // Ensures the filtered table is valid, contains rows, and the result is 0
                if (s.FilterResult == 0 && filteredTable != null && filteredTable.Rows.Count > 0)
                {
                    MessageBox.Show("Filter applied successfully! Items found", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {

                    MessageBox.Show("No items found above the specified price");
                }
            }
            catch
            {
                MessageBox.Show("Please enter a valid price for filtering.");
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            // If one of the fields is blank
            if (tbName.Text == "" || tbPrice.Text == "" || tbDescription.Text == "")
            {
                MessageBox.Show("There are blank fields. Please try again");
                return;
            }

            try
            {
                string name = tbName.Text;
                string description = tbDescription.Text;
                int price = int.Parse(tbPrice.Text);

                // Creates an Item object
                Item newItem = new Item(name, description, price);
                // Sends the new values to the Store and saves the updated table
                DataTable updatedTable = s.InsertItem(newItem);

                if (updatedTable != null)
                {
                    dvgItem.DataSource = updatedTable;
                    MessageBox.Show("Item added successfully");
                }
                else
                {
                    MessageBox.Show("Add failed, there is more than 1 same item");
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Invalid name, description or price");
            }
        }

        private void tbPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // In case the tbCode is empty
            if (tbCode.Text == "")
            {
                MessageBox.Show("Please enter a product code to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Parses the string value into an integer
                // Sends the code to the Store and saves the updated table
                int code = int.Parse(tbCode.Text);
                DataTable DeleteItem = s.DeleteItem(code);

                if (DeleteItem != null)
                {
                    // Shows the updated table without the deleted item
                    dvgItem.DataSource = DeleteItem;
                    MessageBox.Show("Item deleted successfully!");
                }
                else
                {
                    MessageBox.Show("Delete failed");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid code");
            }
        }

        private void btnUpdateDataBase_Click(object sender, EventArgs e)
        {
            // Looping over the rows in the Grid View
            foreach (DataGridViewRow row in dvgItem.Rows)
            {
                // Skips the new empty row
                if (row.IsNewRow)
                {
                    continue;
                }

                // Ensure the fields are not empty or null 
                if (row.Cells["Code"].Value == null || row.Cells["Code"].Value.ToString() == "" ||
                 row.Cells["Name"].Value == null || row.Cells["Name"].Value.ToString() == "")
                {
                    MessageBox.Show("there are null values. please try again");
                    return;
                }
            }

            try
            {
                // Retrieves the table with the newly updated values
                DataTable tableToSend = (DataTable)dvgItem.DataSource;
                // Sends the table to the Store
                s.Update(tableToSend);
                MessageBox.Show("All changes updated successfully");
            }
            catch
            {
                MessageBox.Show("Error updating the database");
            }
        }
    
        private void btnCencelFil_Click(object sender, EventArgs e)
        {
            // Loads all the data from the database
            dvgItem.DataSource = s.itemTable();
        }
    }
}
