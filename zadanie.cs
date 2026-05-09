using System;
class HelloWorld
{

    abstract class Mebel
    {
        public string material { get; set; }
        public int liczbaNog { get; set; }

        public abstract void przeznaczenie();

        public static void jakosc()
        {
            Console.WriteLine("Nasze meble sa najwyzszej jakosci.");
        }

    }

    interface IMontaz
    {
        void montaz(string a);
        void montaz(string a, string b);
    }

    class MebleBiuro : Mebel
    {
        protected string numberSeryjny { get; set; }


        public void przeniesienie(string a)
        {
            Console.WriteLine(a + " przenosi mebel");
        }

        public void przeniesienie(string a, string b)
        {
            Console.WriteLine(a + " i " + b + " przenosza mebel");
        }

        public override void przeznaczenie()
        {
            Console.WriteLine("Ten mebel jest przeznaczony do biura");
        }


        public MebleBiuro(string material)
        {
            this.material = material;
        }
        
        public MebleBiuro(string material, int liczbaNog)
        {
            this.material = material;
            this.liczbaNog = liczbaNog;
        }
    }

    class MebleLazienka : Mebel, IMontaz
    {
        protected string numberSeryjny { get; set; }

        public void montaz(string a)
        {
            Console.WriteLine(a + " montuje mebel");
        }

        public void montaz(string a, string b)
        {
            Console.WriteLine(a + " i " + b + " montuja mebel");
        }

        public override void przeznaczenie()
        {
            Console.WriteLine("Ten mebel jest przeznaczony do lazienki.");
        }


        public MebleLazienka(string material)
        {
            this.material = material;
        }
        
        public MebleLazienka(string material, int liczbaNog)
        {
            this.material = material;
            this.liczbaNog = liczbaNog;
        }
    }

    static void Main()
    {

        MebleBiuro biuro = new MebleBiuro("Kamien", 4);
        MebleBiuro biuro1 = new MebleBiuro("Kamien");

        biuro.przeniesienie("Jan");
        biuro.przeniesienie("Jan", "Adam");

        MebleLazienka lazienka = new MebleLazienka("kamien", 5);

        lazienka.montaz("Jan");
        lazienka.montaz("Jan", "Adam");

        Mebel.jakosc();

        biuro.przeznaczenie();
        lazienka.przeznaczenie();

    }
}