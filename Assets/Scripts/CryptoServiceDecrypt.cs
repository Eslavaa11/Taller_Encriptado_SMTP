using System;
using System.Text;

public static class CryptoServiceDecrypt
{
    // Inverso del paso 3
    static string Numeros_A_Morse(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (char ch in s)
        {
            if (ch == '1') sb.Append('.');
            else if (ch == '2') sb.Append('-');
            else if (ch == '0') sb.Append(' ');
            else sb.Append(ch);
        }
        return sb.ToString();
    }

    // Morse a texto
    static string DeMorse(string s)
    {
        string[] letras = { "a","b","c","d","e","f","g","h","i","j","k","l","m",
                            "n","ñ","o","p","q","r","s","t","u","v","w","x","y","z" };
        string[] morseL = { ".-","-...","-.-.","-..",".","..-.","--.","....","..",
                            ".---","-.-",".-..","--","-.","--.--","---",".--.",
                            "--.-",".-.","...","-","..-","...-",".--","-..-",
                            "-.--","--.." };

        char[] digitos = "0123456789".ToCharArray();
        string[] morseD = { "-----",".----","..---","...--","....-",
                            ".....","-....","--...","---..","----." };

        var sb = new StringBuilder();
        string[] tokens = s.Split(' ', StringSplitOptions.None);

        foreach (string t in tokens)
        {
            if (t.Length == 0) { sb.Append(' '); continue; } 

            int iL = Array.IndexOf(morseL, t);
            if (iL >= 0) { sb.Append(letras[iL]); continue; }

            int iD = Array.IndexOf(morseD, t);
            if (iD >= 0) { sb.Append(digitos[iD]); continue; }

            sb.Append(t);
        }
        return sb.ToString();
    }

    // dígitos a letras de "murciélago"
    static string DeMurcielago(string s)
    {
        string clave = "murcielago";
        string mapa  = "0123456789";
        var sb = new StringBuilder();

        foreach (char ch in s)
        {
            int i = mapa.IndexOf(ch);
            sb.Append(i >= 0 ? clave[i] : ch);
        }
        return sb.ToString();
    }

    // Decifrado completo
    public static string Decrypt(string cifrado)
    {
        string p1 = Numeros_A_Morse(cifrado);
        string p2 = DeMorse(p1);
        string p3 = DeMurcielago(p2);
        return p3;
    }
}
