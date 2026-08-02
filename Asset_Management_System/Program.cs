using Asset_Management_System.Authentication;
using Asset_Management_System.Menu;

namespace Asset_Management_System

{
    internal class Program
    {
        static void Main(string[] args)
        {

            bool loginSuccess = Login.Authenticate();
            if (loginSuccess)
                MainMenu.Show();

        }
    }
}