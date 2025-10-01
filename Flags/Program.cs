using Microsoft.VisualBasic;

namespace Flags
{
    class Program
    {
        static void Main(string[] args)
        {            
            /*
            bool isTrue = true;
            bool isFalse = false;

            if (isTrue || isFalse)
            {
                Console.WriteLine("Both are true");
            }
            */

            /*
            int a = 6; // 110
            int b = 2; // 010

            // & | ~ ^

            int andResult = a & b; // 010 (2)
            */

            //And();
            //Or();
            //Not();
            //Xor();

            /**/
            // Set read and write permissions
            FileAccess permissions = FileAccess.Read | FileAccess.Write;
            Console.WriteLine($"Permissions: {permissions}");
            
            // Check if write permission is set
            var temp = permissions & FileAccess.Write;
            Console.WriteLine($"Temp: {temp}");
            if ((temp) == FileAccess.Write)
            {
                Console.WriteLine("Write permission is set.");
            }
            
            bool canRead = (permissions & FileAccess.Read) == FileAccess.Read;
            bool canWrite = (permissions & FileAccess.Write) == FileAccess.Write;
            bool canExecute = (permissions & FileAccess.Execute) == FileAccess.Execute;
            Console.WriteLine($"Can Read: {canRead}");
            Console.WriteLine($"Can Write: {canWrite}");
            Console.WriteLine($"Can Execute: {canExecute}");
            
            // Remove write permission
            permissions = permissions & ~FileAccess.Write;
            Console.WriteLine($"Updated Permissions: {permissions}");

            if ((permissions & FileAccess.Execute) == 0)
            {
                Console.WriteLine("Execute permission is not set.");
            }
        }

        static void And()
        {
            int a = 6; // 110
            int b = 2; // 010
            int andResult = a & b; // 010 (2)
            Console.WriteLine($"AND Result: {andResult}");
        }

        static void Or()
        {
            int a = 6; // 110
            int b = 2; // 010
            int orResult = a | b; // 110 (6)
            Console.WriteLine($"OR Result: {orResult}");
        }

        static void Not()
        {
            // 11111.....1111111001(-7)
            int a = 6; // 110 -> -7 ()
            int notResult = ~a; // Inverts all bits
            Console.WriteLine($"NOT Result: {notResult}");
        }

        static void Xor()
        {
            int a = 6; // 110
            int b = 2; // 010
            int xorResult = a ^ b; // 100 (4)
            Console.WriteLine($"XOR Result: {xorResult}");
        }
    }
}