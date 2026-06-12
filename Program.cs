namespace LicentaSubiect3_OOP
{
    class Program
    {
        public static void Main(string[] args)
        {
            Client c = new Client(40, 8);

            IOps a = new A(), b = new B(), d = new D();
            c.run(ref a);
            c.run(ref b);
            c.run(ref d);
        }
    }
}