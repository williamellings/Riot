namespace Riot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapar ett nytt objekt av klassen Riotaccount
            Riotaccount acc = new Riotaccount();

            // Sätter attributen (egenskaperna) för objektet
            acc.Riotname = "Noedus";
            acc.Riotpoints = 1300;

            // Anropar en metod som skriver ut info om kontot
            acc.Run();
        }
    }
}