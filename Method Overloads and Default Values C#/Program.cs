
namespace OverloadsAndDefault
{
    class TestingOverloadsAndDefault
    {
        static void Main()
        {
            //If I want PrintWelcomeMessage() to include the default value of the parameter, there can't be an overloaded
            //method with no parameters or it will run without the default value since it is a different method than the one with
            //a default value
            WelcomeMessage.PrintWelcomeMessage();
            //If I use the PrintWelcomeMessage() with no parameters and there is a method with no parameters it can call, then that
            //will be called and no default values from other methods will be used
            WelcomeMessage.PrintWelcomeMessage("Du er smart!");
            WelcomeMessage.PrintWelcomeMessage("Du er sterk!", " Forsiktig på mørke netter");
        }
    }
}