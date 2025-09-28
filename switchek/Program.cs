namespace switchek
{
    
    internal class Program
    {
        static void Old()
        {
            int day = 0;
            string dayName;
            switch (day)
            {
                case 1:
                    dayName = "Hetfo";
                    break;
                case 2:
                    dayName = "Kedd";
                    break;
                case 3:
                    dayName = "Szerda";
                    break;
                default:
                    dayName = "Hetvege";
                    break;
            }
            Console.WriteLine(dayName);
        }
        static void New()
        {
            int day = 0;
            string dayName = day switch
            {
                1 => "Hetfo",
                2 => "Kedd",
                3 => "Szerda",
                _ => "Hetvege"
            };
            Console.WriteLine(dayName);
        }
        static void NewWithIf() 
        {
            int score = 85;
            string grade = score switch
            {
                < 40 => "Elegtelen",
                >= 40 and < 55 => "Elégséges",
                >= 55 and < 70 => "Közepes",
                >= 70 and < 85 => "Jó",
                >= 85 => "Jeles"
                //ebben az esetben nem kell a default, mert minden lehetőséget lefedünk
            };
            Console.WriteLine(grade);
        }
        static void NewWithTypes()
        {
            object day = 0.7;
            string dayName = day switch
            {
                int d when d == 1 => "Hetfo",
                int d when d == 2 => "Kedd",
                int d when d == 3 => "Szerda",
                int _ => "Hetvege",
                string s => $"Nap szovegkent: {s}",
                _ => "tipushiba"
            };
            Console.WriteLine(dayName);
        }
        static void Main(string[] args)
        {
            //Old();
            //New();
            NewWithIf();
            //NewWithTypes();
        }
    }
}
