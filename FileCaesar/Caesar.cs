using System.Text;
using FileCaesar;

namespace FileCaesar;

//Verschlüsselung und Entschlüsselung

public class Caesar
{
    private const string _alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ.,?!:ßäöü \n";
    private int _Schlüssel;
    public string OutputPath { get; set; }
    public string InputPath { get; set; }

    public Caesar(string[] s, int x)
    {
        _Schlüssel = x;
        if (s[2] == "-i" && s[4] == "-o")
        {
            InputPath = s[3];
            OutputPath = s[5];
        }
        else if (s[2] == "-o" && s[4] == "-i")
        {
            InputPath = s[5];
            OutputPath = s[3];
        }
        else
        {
            Console.WriteLine("Fehler bei der eingabe! Halte dich an die Syntax:");
            FileCaesar.Programm.PrintAnleitung();
            Environment.Exit(0);
        }

        FileHandler file = new FileHandler();
        if (s[0] == "-e") //Verschlüsseln
        {
            Verschlüsseln(file.Auslesen(InputPath)); //Klartext Auslesen
        }
        else //Entschlüsseln
        {
            Entschlüsseln(file.Auslesen(InputPath)); //Geheimtext Auslesen
        }

    }

    public void Verschlüsseln(string text) //-e Schlüssel dazu rechnen
    {
        StringBuilder sb = new StringBuilder();
        int index;
        for (int i = 0; i < text.Length; i++)
        {
            index = _alphabet.IndexOf(text[i]) +_Schlüssel;

            index = index % _alphabet.Length;
            if (index<0)
            {
                index += _alphabet.Length;
            }
            //Console.WriteLine(index);
            sb.Append(_alphabet[index]);
        }
        
        FileHandler file = new FileHandler();
        file.Abspeichern(sb.ToString(),OutputPath);
    }
    
    public void Entschlüsseln(string text) // -d Schlüssel abziehen
    {
        StringBuilder sb = new StringBuilder();
        int index;
        for (int i = 0; i < text.Length; i++)
        {
            index = _alphabet.IndexOf(text[i]) -_Schlüssel;
            
            index = index % _alphabet.Length;
            if (index<0)
            {
                index += _alphabet.Length;
            }
            //Console.WriteLine(index);
            sb.Append(_alphabet[index]);
        }
        
        FileHandler file = new FileHandler();
        file.Abspeichern(sb.ToString(),OutputPath);
    }
    
}

