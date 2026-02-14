namespace HeartsDayGreetings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userName, genderInput;
            Console.Write("Enter Name: ");
            userName = Console.ReadLine();

            Console.WriteLine("Enter Gender [M/F]: ");
            genderInput = Console.ReadLine();

            if (genderInput == "M" || genderInput == "m")
            {
                Console.Write("Happy Heart's Day, Mr. " + userName + "!");
            }
            else if (genderInput == "F" || genderInput == "f")
            {
                Console.WriteLine("Happy Heart's Day, Ms. " + userName + "! ");
            }
} } }
