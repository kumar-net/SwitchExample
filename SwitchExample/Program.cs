using System.Diagnostics.Metrics;

namespace SwitchExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("<===We are practising program on switch case===>");
            int day = int.Parse(Console.ReadLine());//Here We are declaring a variable and we are intialising it but we are taking it from Command prompt Window
            switch (day)/*This is a condition based statement. It used to check only one condition.
                           Note: Performance wise switch case is better compare with if Condition.*/
            {
                case 1://Here if condition is true then it will excute and take a break it will come out of the block we can save the time
                    Console.WriteLine("Today is a Monday");
                    break;
                case 2:
                    Console.WriteLine("Today is a Tuesday");
                    break;
                case 3:
                    Console.WriteLine("Today is a Wednesday");
                    break;
                case 4:
                    Console.WriteLine("Today is a Thursday");
                    break;
                case 5:
                    Console.WriteLine("Today is a Friday");
                    break;
                case 6:
                    Console.WriteLine("Today is a Saturday");
                    break;
                case 7:
                    Console.WriteLine("Today is a Sunday");
                    break;
            }
            Console.ReadLine();
        }
    }
}
