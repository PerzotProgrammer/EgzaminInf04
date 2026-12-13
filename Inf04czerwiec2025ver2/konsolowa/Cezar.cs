using System;
using System.Collections.Generic;
using System.Text;

namespace konsolowa
{
    public class Cezar
    {
        public static string Szyfruj(string tresc, int przesuniecie)
        {
            char[] t = tresc.ToLower().ToCharArray();
            przesuniecie %= 26;
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] == ' ') continue;
                int chr = t[i] + przesuniecie;
                if (przesuniecie > 0 && chr > 'z')
                    chr -= 26;
                else if (przesuniecie < 0 && chr < 'a')
                    chr += 26;
                t[i] = (char)chr;
            }
            return string.Join("", t);
        }
    }
}