using System;
using System.Diagnostics;

namespace Structures
{
    class Program
    {
        static void Main(string[] args)
        {
            ISimple a = new SimpleStruct();

            Console.Clear();
            SimpleClass[] arr2 = new SimpleClass[100];
            SimpleStruct[] arr1 = new SimpleStruct[100];
            Console.WriteLine("arr5 " + arr1[5].SC);

            return;


            Days day = Days.Fri;
            Days day2 = (Days)600;

            Days weekend = Days.Sat | Days.Sun;
            Console.WriteLine($"{weekend}, {(int)weekend}");

            Days weekend3 = weekend ^ Days.Sat;
            Console.WriteLine($"{weekend3}, {(int)weekend3}");

            //if ((weekend & Days.Sat) == Days.Sat)
            if (weekend3.HasFlag(Days.Sat))
            {
                Console.WriteLine($"contains Sat");
            }
            if ((weekend3 & Days.Mon) == Days.Mon)
            {
                Console.WriteLine($"contains Mon");
            }

            return;

            string dayString = "Mon";

            Days dayFromString = (Days)Enum.Parse(typeof(Days), dayString);
            Console.WriteLine($"{dayFromString}, {(int)dayFromString}");

            Console.WriteLine($"{Enum.GetUnderlyingType(typeof(Days))}");

            bool isDef = Enum.IsDefined(typeof(Days), (Days)600);
            if (isDef)
                Console.WriteLine($"{day2}, {(int)day2}");

            Console.WriteLine($"{day}, {(int)day}");


            if (day == Days.Mon) { }
            switch (day)
            {
                case Days.Mon:
                    break;
                case Days.Fri:
                    break;
                default:
                    break;
            }

            // // int N = 100_000;
            // // Stopwatch sw = new Stopwatch();
            // // sw.Start();
            // part 5
            // // for (int i = 0; i < N; i++)
            // // {
            // //     var cl = new SimpleClass();
            // //     // cl.AddX(i);
            // //     Add100(cl);
            // // }
            // // var t1 = sw.ElapsedTicks;
            // // sw.Restart();
            // // for (int i = 0; i < N; i++)
            // // {
            // //     var st = new SimpleStruct();
            // //     // st.AddX(i);
            // //     Add100(st);
            // // }
            // // var t2 = sw.ElapsedTicks;
            // // Console.WriteLine($"class: {t1:N2} ;struct: {t2:N2} !");

            // var cl = new SimpleClass();
            // var st = new SimpleStruct();
            // // st.AddX(10);
            // // cl.AddX(10);
            // Console.WriteLine($"class: {cl.X} ;struct: {st.X} !");

            // #part 4
            // Add100(cl);
            // Add100(st);
            // Console.WriteLine($"class: {cl.X} ;struct: {st.X} !");
            // // st = Add100(ref st);
            // // Console.WriteLine($"class: {cl.X} ;struct: {st.X} !");

            // #part 2
            // // var cl2 = new SimpleClass();
            // // var st2 = new SimpleStruct();

            // // st2.AddX(10);
            // // cl2.AddX(10);

            // // // #part 3
            // // st2 = st;
            // // st.X = 100;

            // // cl2 = cl;
            // // cl.X = 100;

            // // Console.WriteLine($"class: {cl.Equals(cl2)} // {cl2.X} ;struct: {st.Equals(st2)} {st2.X} !");



            var catalog = new Catalog();

            Console.WriteLine("User 1");

            var products1 = catalog.GetProducts();

            foreach (var product in products1)
            {
                Console.WriteLine($"{product.Name} - {product.Price}");
            }

            Console.WriteLine("User 2");

            var products2 = catalog.GetProducts();

            foreach (var product in products2)
            {
                Console.WriteLine($"{product.Name} - {product.Price}");
            }

            Console.WriteLine("User 3");

            Console.ReadKey();

            var products3 = catalog.GetProducts();

            foreach (var product in products3)
            {
                Console.WriteLine($"{product.Name} - {product.Price}");
            }
        }

        public interface ISimple
        {
            public int X { get; set; }
            void AddX(int x);
        }

        public class SimpleClass : ISimple
        {
            public int X { get; set; }
            public int Y { get; set; }

            public SimpleClass()
            {

            }
            public SimpleClass(int x)
            {
                X = x;
            }
            // public decimal X1 { get; set; }
            // public decimal X2 { get; set; }
            // public decimal X3 { get; set; }
            // public decimal X4 { get; set; }
            // public decimal X5 { get; set; }

            // public decimal X6 { get; set; }
            // public decimal X7 { get; set; }
            // public decimal X8 { get; set; }

            public void AddX(int x)
            {
                X += x;
            }
        }
        public struct SimpleStruct : ISimple // implemantation 
        {
            public int X { get; set; }
            public int Y { get; set; }

            public SimpleClass SC { get; set; }

            public SimpleStruct(int x)
            {
                X = 100;
                Y = 100;
                SC = new SimpleClass();
            }
            // public SimpleStruct(int x, int y){
            //     X = x;
            //     Y = y;
            // }

            // public decimal X1 { get; set; }
            // public decimal X2 { get; set; }
            // public decimal X3 { get; set; }
            // public decimal X4 { get; set; }
            // public decimal X5 { get; set; }

            // public decimal X6 { get; set; }
            // public decimal X7 { get; set; }
            // public decimal X8 { get; set; }

            public void AddX(int x)
            {
                X += x;
            }
        }


        [Flags]
        public enum Days : long
        {
            None = 0,
            Mon = 1 << 0, // 0000 0001
            Tue = 1 << 1, // 0000 0010 //2,
            Wed = 1 << 2,
            Thu = 0b0000_0100,
            Fri = 0x10,
            Sat = 32,
            Sun = 64,
        }

        // public static void Add100(ISimple sc)
        // {
        //     sc.X += 100; // sc.Add(100);
        // }

        public static void Add100(SimpleClass sc)
        {
            sc.X += 100;
        }
        public static SimpleStruct Add100(SimpleStruct sc)
        {
            sc.X += 100;
            return sc;
        }

        public class Catalog
        {
            private readonly List<Product> _products = new List<Product>()
    {
        new Product("Apple", 2m), //хранится в куче
        new Product("Banana", 4m), //хранится в куче
        new Product("Orange", 10m), //хранится в куче
    };


            //YAGNI - You aren't gonna need it
            public Product[] GetProducts()
            {
                var discountedProducts = new List<Product>(_products.Count);
                if (DateTime.UtcNow.DayOfWeek == DayOfWeek.Sunday)
                {
                    foreach (Product item in _products)
                    {
                        Product discountedProduct = item; //копия значимого типа
                        discountedProduct.Price *= 0.5m;
                        discountedProducts.Add(discountedProduct);
                    }
                    return discountedProducts.ToArray();
                }
                else
                {
                    return _products.ToArray();
                }
            }

            public void AddProduct(Product product)
            {
                _products.Add(product);
            }

            public void PrintProducts()
            {
                foreach (var product in _products)
                {
                    Console.WriteLine($"{product.Name} - {product.Price}");
                }
            }

            public void ClearProducts()
            {
                _products.Clear();
            }

            public void RemoveProduct(Product product)
            {
                _products.Remove(product);
            }
        }

        //class - ссылочный тип
        //struct - значимый тип
        public struct Product
        {
            public Product(string name, decimal price)
            {
                Name = name;
                Price = price;
            }

            public string Name { get; set; }
            public decimal Price { get; set; }
        }

    }
}