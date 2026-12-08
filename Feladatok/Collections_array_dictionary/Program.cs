namespace Collections_array_dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1.1");
            int[] dailyVisitors = { 120, 180, 150, 240, 300 };

            Dinosaur Rex = new Dinosaur("Rex", 12, 8000, true);
            Dinosaur Blue = new Dinosaur("Blue", 5, 150, true);
            Dinosaur Leafy = new Dinosaur("Leafy", 20, 6000, false);
            Dinosaur Spike = new Dinosaur("Spike", 15, 4000, false);
            Dinosaur Tiny = new Dinosaur("Tiny", 2, 3, true);
            Dinosaur Thunder = new Dinosaur("Thunder", 30, 25000, false);

            Dinosaur[] Dinok = {Rex, Blue, Leafy, Spike, Tiny, Thunder};

            int ossz_latogato = 0;
            double atlag = 0;
            int husevok = 0;
            Console.WriteLine("1.2");
            for (int i = 0; i < dailyVisitors.Length; i++) 
            {
                Console.WriteLine(dailyVisitors[i]);
                ossz_latogato += dailyVisitors[i];
            }

            Console.WriteLine("1.3");
            foreach(var i in Dinok)
            {
                if(i.IsCarnivore == true)
                {
                    husevok += 1;
                }
            }

            atlag = ossz_latogato / dailyVisitors.Length;
            Console.WriteLine(ossz_latogato);
            Console.WriteLine(atlag);

            Console.WriteLine("1.4");
            Console.WriteLine($"Tömb elemeinek szama: {Dinok.Length}");
            Console.WriteLine("1.5");
            Console.WriteLine($"elso dino neve: {Dinok[0].Name}");
            Console.WriteLine($"utolso dino neve: {Dinok[Dinok.Length -1].Name}");
            Console.WriteLine("1.6");
            Console.WriteLine($"Husevok szama: {husevok}");

            Console.WriteLine("1.7");
            foreach(var i in Dinok)
            {
                if(i.Weight >1000)
                {
                    Console.WriteLine($"1000kg-nal nehezebb dinok: {i.Name}");
                }
            }

            Dinosaur maxtomeg = Dinok[0];

            foreach (var i in Dinok)
            {
                if(i.Weight > maxtomeg.Weight)
                {
                    maxtomeg = i;
                }
            }
            Console.WriteLine("1.8");
            Console.WriteLine($"Legnehezebb dino: {maxtomeg.Weight}kg, {maxtomeg.Name}");


            Dictionary<int, int> VisitorsCount = new Dictionary<int, int>();

        }
    }
}
