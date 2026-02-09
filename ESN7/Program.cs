namespace ESN7
{

    internal class Program
    {
        static int ContaLettere(string p, char lett)
        {
            int c = 0;

            p= p.ToLower();

            for (int i = 0; i < p.Length; i++)
            {

                if (p[i] == lett)
                {
                    c = c + 1;
                }

            }

            return c;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Es 7");

            string p;
            char l;

            Console.Write("DImmi una parola: ");
            p = Console.ReadLine();

            Console.Write("Dimmi una lettera: ");
            l = Console.ReadLine()[0]; // metodo trovato so google per far inserire un char da tastiera

            Console.WriteLine($"Numero di {l}: {ContaLettere(p, l)}");


        }
    }

}
