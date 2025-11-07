using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;


namespace DaysofTheweekEn
{ 
    class Program
    {
         static void Main(string[] arg)
        {
            // try/catch block to catch errors
            try
            {

                // Prompt User to enter the current days of the week
                Console.WriteLine("Please enter the current day of the week");
                string input = Console.ReadLine();

                // Assign the value to a variable of the enum data type
                DayOfWeek currentDay = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), input);

                //Display confirmation
                Console.WriteLine("\n You entered: " + currentDay);

                if (currentDay == DayOfWeek.Saturday || currentDay == DayOfWeek.Sunday)
                {
                    Console.WriteLine("It's the weekend! have fun");

                }
                else
                {
                    Console.WriteLine("It's a week day");
                }
            }
            
            catch (Exception ex)
            {
                Console.WriteLine("\nInvalid input. Please enter an actual day of the week.");
            }
                Console.ReadLine();
            {
            

            }
            
        }

        
    }
}