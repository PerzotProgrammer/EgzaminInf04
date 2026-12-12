import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {
        Notatka n1 = new Notatka("Testowa 1", "To jest treść testowej notatki 1");
        Notatka n2 = new Notatka("Testowa 2", "To jest treść testowej notatki 2");

        n1.tytulTresc();
        n1.wypiszWszystko();
        n2.tytulTresc();
        n2.wypiszWszystko();
    }
}
