/*
Alina Diwald
08.05.2025
File
Ver- und Entschlüsseln von Textdatein mit Caesar 
*/

using System.Text;

namespace FileCaesar   // -e 2 -i D:\MGIN_DateiSpielplatz_Test\Klartext.txt -o D:\MGIN_DateiSpielplatz_Test\GeheimText.txt
                        // -d 2 -o D:\MGIN_DateiSpielplatz_Test\Klartext.txt -i D:\MGIN_DateiSpielplatz_Test\GeheimText.txt
{
    class Programm
    {
        public static void Main(string[] args) //-d ist entschlüsseln
                                                //-e ist verschlüssel 
        {
            foreach (var x in args)
            {
                Console.Write(x+" ");
            }
            Console.WriteLine("");
            
            Console.WriteLine("----------------------------------------------------------------------");

          // PrintAnleitung();
            
            if ((args[0]== "-d" || args[0]=="-e"))
            {
                if (Int32.TryParse(args[1], out int x))
                {
                    Caesar c = new Caesar(args, x); 
                }
                else
                {
                    Console.WriteLine("Der Schlüssel muss eine Zahl sein");
                    PrintAnleitung();
                    Environment.Exit(0);
                }
            }
            else
            {
                Console.WriteLine("Syntax stimmt nicht");
                PrintAnleitung();
                Environment.Exit(0);
            }
            Console.WriteLine("Fertig");
            
        }
        public static void PrintAnleitung()
        {
            Console.WriteLine("Syntax Entschlüsseln: -d <ganz Zahl> -i <Imputpath> -o <Outputpath>");
            Console.WriteLine("Syntax Verschlüsseln: -e <ganz Zahl> -i <Imputpath> -o <Outputpath>");
        }
    }
}