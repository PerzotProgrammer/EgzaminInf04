using System;
using System.Collections.Generic;
using System.Text;

namespace konsolowa
{
    public static class GeneratorHasla
    {
        private const string maleLitery = "qwertyuiopasdfghjklzxcvbnm";
        private const string wielkiLitery = "QWERTYUIOPASDFGHJKLZXCVBNM";
        private const string polskieLitery = "ąęłńóśżźĄĘŁŃÓŚŻŹ";
        private const string cyfry = "1234567890";
        private const string specjalne = "!@#$%^&*()_+";

        /*
         * nazwa funkcji: Generuj
         * opis funkcji: Generuje 12-znakowe hasło z losowych znaków, podanych w stałych tej klasy
         * parametry: brak
         * zwracany typ i opis: string - wygenerowane hasło
         * autor: 00000000000
         */

        public static string Generuj()
        {
            string haslo = string.Empty;

            for (int i = 0; i < 3; i++)
                haslo += maleLitery[Random.Shared.Next(0, maleLitery.Length)];
            for (int i = 0; i < 3; i++)
                haslo += wielkiLitery[Random.Shared.Next(0, wielkiLitery.Length)];
            for (int i = 0; i < 2; i++)
                haslo += polskieLitery[Random.Shared.Next(0, polskieLitery.Length)];
            for (int i = 0; i < 2; i++)
                haslo += cyfry[Random.Shared.Next(0, cyfry.Length)];
            for (int i = 0; i < 2; i++)
                haslo += specjalne[Random.Shared.Next(0, specjalne.Length)];

            char[] hasloChar = haslo.ToCharArray();
            for (int i = 0; i < 100; i++)
            {
                int idx1 = Random.Shared.Next(0, hasloChar.Length);
                char temp = hasloChar[idx1];
                int idx2 = Random.Shared.Next(0, hasloChar.Length);
                hasloChar[idx1] = hasloChar[idx2];
                hasloChar[idx2] = temp;
            }


            return string.Join("", hasloChar);
        }
    }
}
