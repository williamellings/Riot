namespace Riot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapar ett nytt objekt av klassen Riotaccount
            Riotaccount acc = new Riotaccount();

            

            // Anropar en metod som skriver ut info om kontot
            acc.Message();

            //nytt objekt av klassen diamond med metoden som kommer att this player does not sleep. 
            Diamond sleeper = new Diamond();
            sleeper.Message();
            
        }
    }
}