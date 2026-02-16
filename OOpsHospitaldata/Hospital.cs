using System;
using System.Collections.Generic;
using System.Text;

namespace OOpsHospitaldata
{
    internal class Hospital
    {
        public int doctorage, doctorid, doctorfee;
        public string doctorname, hospitaladdress;
        public void docinfo()
        {
            Console.WriteLine($"Enter doctor id :");
            doctorid = int.Parse(Console.ReadLine());
            Console.WriteLine($"Enter Doctor name :");
            doctorname = Console.ReadLine();
            Console.WriteLine($"Enter Doctor age :");
            doctorage = int.Parse(Console.ReadLine());
            Console.WriteLine($"Enter Doctor fee :");
            doctorfee = int.Parse(Console.ReadLine());
            Console.WriteLine($"Enter Hospital address :");
            hospitaladdress = Console.ReadLine();
        }
        public void getdetails()
        {
            Console.WriteLine($"Enter Doctor id is {doctorid}");
            Console.WriteLine($"Enter Doctor name is {doctorname}");
            Console.WriteLine($"Enter Doctor hospital address is {hospitaladdress}");
            Console.WriteLine($"Enter Doctor age {doctorage}");
            Console.WriteLine($"Enter Doctor fee is  {doctorfee}");
        }
    }
}
