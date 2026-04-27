using System;

class Program
{
    static void Main()
    {
        // -------------------------------
        // WHILE LOOP WITH BOOLEAN CHECK
        // -------------------------------

        // Create a boolean variable and set it to false
        bool keepRunning = false;

        // This while loop will run ONLY while keepRunning == false
        // The loop stops when keepRunning becomes true
        while (keepRunning == false)
        {
            Console.WriteLine("Inside WHILE loop: keepRunning is false.");

            // Change the value so the loop ends after one run
            keepRunning = true;
        }


        // -------------------------------
        // DO-WHILE LOOP WITH BOOLEAN CHECK
        // -------------------------------

        // Create another boolean variable
        bool continueLoop = true;

        // A do-while loop ALWAYS runs at least once
        do
        {
            Console.WriteLine("Inside DO-WHILE loop: continueLoop is true.");

            // Change the value so the loop stops after one run
            continueLoop = false;

        } while (continueLoop == true); // Loop continues only if this is true


        // Pause the console so the user can read the output
        Console.WriteLine("Press Enter to exit.");
        Console.ReadLine();
    }
}
