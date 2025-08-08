namespace BroCodeMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Method = performs a section of code, whenever its called "invoked"
            // Benefit = Lets us reuse code, w/out having to rewrite it multiple times.

            String name = "Bro";
            int age = 30;

            singHappyBirthday(name, age);
            

            Console.ReadKey();
        }

        static void singHappyBirthday(String birthdayBOY, int yearsOld)
        {
            Console.WriteLine("Happy birthday to you");
            Console.WriteLine("Happy birthday to you");
            Console.WriteLine("Happy birthday dear " + birthdayBOY);
            Console.WriteLine("You are " + yearsOld + "years old");
            Console.WriteLine("Happy birthday to you");
            Console.WriteLine("Hip hip hooray!");
            Console.WriteLine();

        }
    }
}
