namespace Riot
{
    // Klassen Riotaccount (ritning för objektet)
    public class Riotaccount
    {
        public string Riotname;
        public int Riotpoints;

        public void Run()
        {
            Console.WriteLine($"Namn: {Riotname}, Balance: {Riotpoints}");
        }
    }
}
