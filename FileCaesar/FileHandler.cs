namespace FileCaesar;

//Lesen und abspeichern in Files

public class FileHandler
{
    public void Abspeichern(string text, string outputpath)
    {
        if (!File.Exists(outputpath))
        {
            File.WriteAllText(outputpath,text);
        }
        else
        {
            Console.WriteLine("Output path stimmt nicht");
            Programm.PrintAnleitung();
            Environment.Exit(0);
        }

    }

    public string Auslesen(string inputpath)
    {
        if (File.Exists(inputpath))
        {
            return File.ReadAllText(inputpath);
        }
        else
        {
            Console.WriteLine("Input path stimmt nicht");
            Programm.PrintAnleitung();
            Environment.Exit(0);
            return null;
        }
        
    }
}
