namespace Riot
{
    // Klassen Riotaccount (ritning för objektet)
    public class Riotaccount
    {

        //public attributer av klassen Riotaccount
        public string Riotname;
        public int Riotpoints;


        //metod av klassen riotaccount
        public void Showsum()
        {
            Console.WriteLine($"ditt användar namn är {Riotname}, och du har {Riotpoints} som du kan köpa fina skins som gör dig mycket bättre på spelet tydligen");
        }

        public void Message()
        {
            Console.WriteLine($"Detta är ett lite bannable meddealande");
        }

    }

    //subklasser som ärver allt från old
    public class Diamond : Riotaccount
    {
        //nya attributer + allt från Riotaccount
        public decimal speltid;

        //ny metod + allt från ritoaccount
        public new void Message()
        {
            Console.WriteLine("this player does not sleep");
        }
    }
}
