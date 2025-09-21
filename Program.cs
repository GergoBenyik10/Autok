using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace autok
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            List<Class3> list = new List<Class3>();
            try
            {

                foreach (var egySor in File.ReadAllLines("autok.txt"))
                {

                    list.Add(new Class3(egySor));
                }
                Console.WriteLine(list.Count);

                Class3 legnagyobb = list[0];
                foreach (Class3 item in list)
                {

                    
                    if (item.ar > legnagyobb.ar)
                    {
                        legnagyobb =item;  
                    }
                    
                }
                Console.WriteLine($" {legnagyobb.rendszam},{legnagyobb.tipus},{legnagyobb.szin},{legnagyobb.evszam},{legnagyobb.ar},{legnagyobb.tulajdonos}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            StreamWriter kiFajl = new StreamWriter("kiiras.txt");

            foreach (var elem in list)
            {
                
                    kiFajl.WriteLine($"{elem.tipus} {elem.szin} {elem.tulajdonos}");
                
            }
            kiFajl.Close();
            Console.ReadKey();
        }

    }
}
