namespace ZAG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product product = new Product("Phone", 3000, Category.Electronics);

            
            product.Price = -50;

            product.Location = new Location { X = 2, Y = 4 };

            Console.WriteLine("Name: " + product.Name);
            Console.WriteLine("Price: " + product.Price);
            Console.WriteLine("Category: " + product.Category);
            Console.WriteLine("Location: X=" + product.Location.X + ", Y=" + product.Location.Y);
        }
    }
    enum Category
    {
        Food,
        Electronics,
        Clothing
    }

    struct Location
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    class Product
    {
        // Private Fields
        private string name;
        private double price;
        private Category category;
        private Location location;

        // Properties
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Invalid Price");
                }
                else
                {
                    price = value;
                }
            }
        }

        public Category Category
        {
            get { return category; }
            set { category = value; }
        }

        public Location Location
        {
            get { return location; }
            set { location = value; }
        }

        // Constructor
        public Product(string name, double price, Category category)
        {
            this.name = name;
            this.price = price;
            this.category = category;
        }
    }
}
