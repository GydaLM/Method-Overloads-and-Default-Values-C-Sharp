
namespace OverloadsAndDefault
{
    internal class WelcomeMessage
    {
        //If I want the method with a default parameter value to run when I don't send a parameter when running the method,
        //this method can't be here as it will run instead of the one with a default value.
        public static void PrintWelcomeMessage()
        {
            Console.WriteLine("Hei og velkommen ");
        }
        //The same goes for this method, if I want the default value to appear I can't overload with multiple methods
        public static void PrintWelcomeMessage(string compliment = "Du er snill!")
        {
            Console.WriteLine("Hei og velkommen " + compliment);
        }
        public static void PrintWelcomeMessage(string compliment = "Du er snill!", string advice = "Forsiktig på glatt føre")
        {
            Console.WriteLine("Hei og velkommen " + compliment + advice);
        }
    }
}
