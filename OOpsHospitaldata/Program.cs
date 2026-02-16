namespace OOpsHospitaldata
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("The program starts here");
            Hospital hp = new Hospital();
            hp.docinfo();
            Console.WriteLine($"we will get the values");
            hp.getdetails();
            Console.ReadLine();
        }
    }
}
