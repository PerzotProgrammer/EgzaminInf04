using konsolowa;

namespace testy
{
    public class CezarUnitTest
    {
        [Fact]
        public void Test_Szyfruj_CzyDziala()
        {
            Assert.Equal("def", Cezar.Szyfruj("abc", 3));
        }

        [Fact]
        public void Test_Szyfruj_CzyZwijaAlfabet()
        {
            Assert.Equal("abc", Cezar.Szyfruj("xyz", 3));
        }

        [Fact]
        public void Test_Szyfruj_CzyPrzyUjemnymKluczuOdszyfruje()
        {
            Assert.Equal("abc", Cezar.Szyfruj("def", -3));
        }

        [Fact]
        public void Test_Szyfruj_CzyDzialaPrzyKluczuWiekszymNizAlfabet()
        {
            Assert.Equal("def", Cezar.Szyfruj("abc", 29));
        }

        [Fact]
        public void Test_Szyfruj_CzyDzialaZSpacjaWTekscie()
        {
            Assert.Equal("cd ef", Cezar.Szyfruj("ab cd", 2));
        }
    }
}
