internal class Program
{
    private static void Main(string[] args)
    {
        StructExample struct1 = new StructExample { Value = 1 };
        StructExample struct2 = struct1; // Copy by value
        struct2.Value = 2;

        ClassExample class1 = new ClassExample { Value = 1 };
        ClassExample class2 = class1; // Copy by reference
        class2.Value = 2;

        Console.WriteLine($"Struct1 Value: {struct1.Value}"); // stract2 din not affect struct1
        Console.WriteLine($"Class1 Value: {class1.Value}"); // class2 change class1
    }
}