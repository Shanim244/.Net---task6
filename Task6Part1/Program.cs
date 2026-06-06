namespace Task6Part1
{
    internal class Program
    {
        // Shani Maroz
        // 211579263
        static void Main(string[] args)
        {
            Store s = new Store();
            Console.WriteLine(s);

            s.AddItem(new Item("milkey", "Milkey is popular in Israel", 6));
            s.AddItem(new Item("cottage", "Basic diary product", 4));
            Console.WriteLine(s);

            s.DeleteItemFromDB(1);
            Console.WriteLine(s);
        }
    }
}
