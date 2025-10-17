using System;
using System.Text;

public static class CryptoService
{
    // 1) Murciélago: letras a dígitos
    static string Murcielago(string s)
    {
        string clave = "murcielago";
        string mapa  = "0123456789";
        var sb = new StringBuilder();

        foreach (char ch in s)
        {
            char c = char.ToLower(ch);
            int i = clave.IndexOf(c);
            sb.Append(i >= 0 ? mapa[i] : ch);
        }
        return sb.ToString();
    }

    // 2) Morse que acepta letras y dígitos 0-9
    static string A_Morse(string s)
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
        foreach (char ch in s)
        {
            char c = char.ToLower(ch);

            int li = Array.IndexOf(letras, c.ToString());
            if (li >= 0) { sb.Append(morseL[li]).Append(' '); continue; }  
                
            int di = Array.IndexOf(digitos, c);
            if (di >= 0) { sb.Append(morseD[di]).Append(' '); continue; }

            
            sb.Append(c);
        }
        return sb.ToString().TrimEnd();
    }

    // 3) Numérico: símbolos Morse a dígitos
    // '.' -> '1'   '-' -> '2'   ' ' -> '0'
    static string Morse_A_Numeros(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (char ch in s)
        {
            if (ch == '.') sb.Append('1');
            else if (ch == '-') sb.Append('2');
            else if (ch == ' ') sb.Append('0');
            else sb.Append(ch); // por si se coló algún símbolo raro
        }
        return sb.ToString();
    }

    // Flujo completo de cifrado
    public static string Encrypt(string plano)
    {
        string p1 = Murcielago(plano);
        string p2 = A_Morse(p1);
        string p3 = Morse_A_Numeros(p2);
        return p3;
    }
}
