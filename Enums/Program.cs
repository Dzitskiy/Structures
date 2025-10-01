namespace Enums
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DayOfWeek today = DayOfWeek.Monday;
            Console.WriteLine($"Today is: {today}");

            if (today == DayOfWeek.Monday)
            {
                Console.WriteLine("It's Monday, the start of the week!");
            }

            today = DayOfWeek.Tuesday;
            int dayNumber = (int)today;
            Console.WriteLine($"Today is: {today}, which is day number {dayNumber} of the week.");

            dayNumber = 4;
            DayOfWeek specificDay = (DayOfWeek)dayNumber;
            Console.WriteLine($"Day number {dayNumber} corresponds to: {specificDay}");

            int invalidDayNumber = 10;
            DayOfWeek invalidDay = (DayOfWeek)invalidDayNumber;
            Console.WriteLine($"Day number {invalidDayNumber} corresponds to: {invalidDay} (not defined in enum)");

            /**/
            int directionValue = 5; // 0=North, 1=East, 2=South, 3=West

            if (Enum.IsDefined(typeof(Direction), directionValue))
            {
                Direction dir = (Direction)directionValue;
                Console.WriteLine($"Direction value {directionValue} corresponds to: {dir}");
            }
            else
            {
                Console.WriteLine($"Direction value {directionValue} is not defined in the Direction enum.");
            }

            today = DayOfWeek.Wednesday;
            if (today > DayOfWeek.Monday)
            {
                Console.WriteLine($"{today} is later in the week than Monday.");
            }

            foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
            {
                Console.WriteLine($"Day: {day}, Value: {(int)day}");
            }

            today = DayOfWeek.Friday;
            string dayString = today.ToString();    
            Console.WriteLine($"String representation of today is: {dayString}");

            string input = Console.ReadLine();
            var inputDay = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), input);
            Console.WriteLine($"Parsed string '{input}' to enum: {inputDay}");
            /**/

            input = "Holiday";
            DayOfWeek inputDayOfWeek;
            if (Enum.TryParse(input, out inputDayOfWeek))
            {
                Console.WriteLine(inputDayOfWeek);
            }
            else
            {
                Console.WriteLine($"'{input}' is not a valid DayOfWeek");
            }           
        }
    }
}