using System;
using System.Text;

class Program
{
    // Conversie din orice bază (2–16) în baza 10
    static int ConvertToDecimal(string numar, int bazaSursa)
    {
        int rezultat = 0;
        int putere = 1;

        for (int i = numar.Length - 1; i >= 0; i--)
        {
            char c = numar[i];
            int valoare;

            if (c >= '0' && c <= '9')
                valoare = c - '0';
            else
                valoare = char.ToUpper(c) - 'A' + 10;

            rezultat += valoare * putere;
            putere *= bazaSursa;
        }

        return rezultat;
    }

    // Conversie din baza 10 în orice bază (2–16)
    static string ConvertFromDecimal(int numar, int bazaDestinatie)
    {
        if (numar == 0) return "0";

        StringBuilder sb = new StringBuilder();
        while (numar > 0)
        {
            int rest = numar % bazaDestinatie;
            sb.Insert(0, rest < 10 ? (char)('0' + rest) : (char)('A' + rest - 10));
            numar /= bazaDestinatie;
        }

        return sb.ToString();
    }

    // Conversie rapidă din baza 2 în baza 8
    static string ConvertBinaryToOctal(string binar)
    {
        while (binar.Length % 3 != 0)
            binar = "0" + binar;

        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < binar.Length; i += 3)
        {
            string grup = binar.Substring(i, 3);
            int valoare = Convert.ToInt32(grup, 2);
            sb.Append(valoare);
        }
        return sb.ToString();
    }

    // Conversie rapidă din baza 2 în baza 16
    static string ConvertBinaryToHex(string binar)
    {
        while (binar.Length % 4 != 0)
            binar = "0" + binar;

        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < binar.Length; i += 4)
        {
            string grup = binar.Substring(i, 4);
            int valoare = Convert.ToInt32(grup, 2);
            sb.Append(valoare.ToString("X"));
        }
        return sb.ToString();
    }

    static void Main()
    {
        Console.WriteLine("=== Conversie număr dintr-o bază în alta ===");
        Console.Write("Introduceți numărul: ");
        string numar = Console.ReadLine();

        Console.Write("Baza sursă (2–16): ");
        int bazaSursa = int.Parse(Console.ReadLine());

        Console.Write("Baza destinație (2–16): ");
        int bazaDestinatie = int.Parse(Console.ReadLine());

        string rezultat;

        // Conversii rapide
        if (bazaSursa == 2 && bazaDestinatie == 8)
        {
            rezultat = ConvertBinaryToOctal(numar);
        }
        else if (bazaSursa == 2 && bazaDestinatie == 16)
        {
            rezultat = ConvertBinaryToHex(numar);
        }
        else
        {
            int inZecimal = ConvertToDecimal(numar, bazaSursa);
            rezultat = ConvertFromDecimal(inZecimal, bazaDestinatie);
        }

        Console.WriteLine($"\nRezultatul conversiei: {rezultat}");
    }
}