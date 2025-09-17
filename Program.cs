namespace Riot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapar ett nytt objekt av klassen Riotaccount
            Admin Player = new Admin();
            // Anropar en metod som skriver ut meddelandet
            Player.Message();
        }
    }
}