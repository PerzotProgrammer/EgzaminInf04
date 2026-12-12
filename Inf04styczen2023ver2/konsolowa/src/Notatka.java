/*
 ************************************************************************************
 *  klasa: Notatka
 *  opis: Klasa do przechowywania notatek
 *  pola: liczbaNotatek - statyczna liczba całkowita do przechowywania liczby notatek
 *        id - liczba całkowita do identyfikacji notatki
 *        tytul - ciąg znaków, tytuł notatki
 *        tresc - ciąg znaków, treść notatki
 *  autor: 00000000000
 ************************************************************************************
 */
public class Notatka {
    private static int liczbaNotatek = 0;
    private final int id;
    private String tytul;
    private String tresc;


    public Notatka(String tytul, String tresc) {
        liczbaNotatek++;
        id = liczbaNotatek;
        this.tytul = tytul;
        this.tresc = tresc;
    }

    public void tytulTresc() {
        System.out.println(tytul + "\n" + tresc);
    }

    public void wypiszWszystko() {
        System.out.println(liczbaNotatek + " - " + id + " - " + tytul + " - " + tresc);
    }
}
