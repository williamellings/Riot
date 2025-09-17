namespace Riot
{
    // HUVUDKLASS
    public class Bannedplayer
    {
        // Publik string = är text, int = siffror
        public string bannad;
        public int Tid;

        // Ny metod skriva ut information som är virtuell som skippar alla andra klasser
        public virtual void YouareBanned()
        {
            Console.WriteLine("du är bannad");
        }
    }
    //alla ovveride "överhör" om man säger så för den första metoden
    //class som ärver från bannendplayer
    public class Riotaccount : Bannedplayer
    {
        // Ny metod som overridar den första metoden
        public override void YouareBanned()
        {
            Console.WriteLine("riotuser, du är fortfarande bannad");
        }
    }

    //class som ärver från bannendplayer osv
    public class Moderator : Bannedplayer
    {
        // Ny metod som overridar den första metoden
        public override void YouareBanned()
        {   
            Console.WriteLine("admin, du är fri");
        }
    }
    //class som ärver från bannendplayer
    public class Admin : Bannedplayer
    {
        // Ny metod som overridar den första metoden
        public override void YouareBanned()
        {
            Console.WriteLine("moderatorn du är verkligen bannad");
        }
    }
}
