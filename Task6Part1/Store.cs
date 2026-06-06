using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6Part1
{
    // Shani Maroz
    // 211579263
    internal class Store
    {
        // Fields
        Item[] item;         
        int actualCount;
        DBConnection db;       
        
        // Constractor
        public Store()
        {
            item = new Item[0];
            actualCount = 0;
            db = new DBConnection();
        }

        public void AddItem(Item newItem)
        {
            // Checks if the item is empty
            if (actualCount == 0)
            {
                newItem.ProductCode = 1;
            }
            else
            {
                // In case the array is not empty
                newItem.ProductCode = item[actualCount - 1].ProductCode + 1;
            }

            // Insert the item into the database
            int rowsAffected = db.AddItemToDB(newItem);

            if (rowsAffected > 0)
            {
                // Checks if the array is full
                if (actualCount == item.Length)
                {
                    int newSize;

                    if (item.Length == 0)
                    {
                        newSize = 2;
                    }
                    else
                    {
                        // Doubles the array capacity
                        newSize = item.Length * 2; 
                    }

                    // Creates a temporary larger array
                    Item[] tempArray = new Item[newSize];
                    for (int i = 0; i < actualCount; i++)
                    {
                        tempArray[i] = item[i];
                    }

                    // Copying the temp array into the bigger array
                    item = tempArray;
                }

                item[actualCount] = newItem;
                actualCount++;
                Console.WriteLine("1 new item added!");
            }
        }

        public void DeleteItemFromDB(int productCode)
        {
            // Deleting the item from the data base
            int rowsAffected = db.DeleteItemFromDB(productCode);

            // If the delete was successful
            if (rowsAffected > 0)
            {
                int newSize;

                if (item.Length > 0 && actualCount > 0)
                {
                    newSize = actualCount - 1;
                    Item[] tempArray = new Item[newSize];

                    int j = 0;

                    // Copies all items except the deleted one
                    for (int i = 0; i < actualCount; i++)
                    {
                        if (item[i].ProductCode != productCode)
                        {
                            tempArray[j] = item[i];
                            j++; 
                        }
                    }

                    item = tempArray;
                    actualCount--;
                    Console.WriteLine("1 item deleted!");

                }
                else
                {
                    Console.WriteLine("The items does not deleted");
                }              
            }          
        }

        public override string ToString()
        {
            if (actualCount == 0)
            {
                return "No Items\n"; 
            }

            string res = "";
            for (int i = 0; i < actualCount; i++)
            {
                res += item[i].ToString() + "\n";
            }
            return res;
        }
    }
}
