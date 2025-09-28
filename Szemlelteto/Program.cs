namespace Szemlelteto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(i);
            }
            int i = 0;
            int j = 0;
            while (i<0)
            {
                Console.WriteLine(i);
                i++;
            }

            do
            {
                Console.WriteLine(j);
                j++;
            } while (j<0);

            string nev = "Béla";
            foreach (char item in nev)
            {
                Console.WriteLine(item);
            }

            int[] tomb = { 1, 2, 3, 4, 5 };
            //Console.WriteLine(tomb[5]);
            foreach (int item in tomb)
            {
                Console.WriteLine(item);
            }*/
            int[] tomb = new int[5];
            tomb[0] = 1;
            tomb[2] = 10;
            for (int i = 0; i < tomb.Length; i+=2)
            {
                Console.WriteLine(tomb[i]);
            }

        }
    }
}
