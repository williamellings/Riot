namespace Riot
{
    // Klassen Riotaccount public
    public class Riotaccount
    {
        //privat attribut som skyddar så ingen annan ser i en app eller i spel
        //nu är riotponts hemliga 
        // understreck är för att skilja på privata fälten och dem publika.
        private int _riotpoints;
        private string _name;

        //public klass med int och string som kopplar attributerna
        public Riotaccount(int points, string name)
        {
            _riotpoints = points;
            Riotname = name;
        }
        //public metod för att komma åt dem privata attributerna 
        public string Riotname
        {
            get { return _name; }
            set { _name = value; }
        }

        public int Riotpoints
        {
            get { return _riotpoints; }
            set { _riotpoints = value; }
        }


    }
}
