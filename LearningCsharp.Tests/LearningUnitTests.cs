using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LearningCsharpLibrary.Fundamentals;
using LearningCsharpLibrary.Fundamentals.Classes;
using Xunit;

namespace LearningCsharp.Tests
{
    /*
     *  Test jednostkowy sprawdza mały fragment kodu w oderwaniu od reszty (bez bazy, sieci i plików).
     *  Uruchamianie: dotnet test albo Test Explorer w Visual Studio.
     *
     *  Budowa testu (AAA):
     *  - Arrange - przygotowanie danych,
     *  - Act     - wywołanie testowanego kodu,
     *  - Assert  - sprawdzenie wyniku.
     *
     *  Dobry test jest szybki, powtarzalny i niezależny od kolejności uruchamiania.
     *  Nazwa mówi, co się zepsuło: Metoda_Warunek_OczekiwanyWynik.
     */
    public class LearningUnitTests
    {
        // Fact - pojedynczy przypadek.
        [Fact]
        public void Equals_SameNameAndNumber_ReturnsTrue()
        {
            // Arrange
            LearningClasses first = new("name", 1);
            LearningClasses second = new("name", 1);

            // Act
            bool result = first.Equals(second);

            // Assert
            Assert.True(result);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }

        // Theory - ten sam test dla wielu danych. Warto sprawdzać wartości graniczne.
        [Theory]
        [InlineData("", 3, "")]
        [InlineData("abc", 3, "abc")]
        [InlineData("abcd", 3, "abc...")]
        public void Truncate_GivenText_ReturnsExpected(string text, int maxLength, string expected)
        {
            Assert.Equal(expected, text.Truncate(maxLength));
        }

        // MemberData - gdy danych nie da się zapisać jako stałych w atrybucie.
        [Theory]
        [MemberData(nameof(EverySecondData))]
        public void EverySecond_GivenNumbers_ReturnsExpected(int[] numbers, int[] expected)
        {
            Assert.Equal(expected, numbers.EverySecond()); // dla kolekcji porównuje elementy
        }

        public static IEnumerable<object[]> EverySecondData()
        {
            yield return new object[] { new int[0], new int[0] };
            yield return new object[] { new[] { 1 }, new[] { 1 } };
            yield return new object[] { new[] { 1, 2, 3 }, new[] { 1, 3 } };
        }

        [Fact]
        public void Truncate_NullText_Throws()
        {
            string text = null;
            Assert.Throws<NullReferenceException>(() => text.Truncate(1));
        }

        // Test asynchroniczny zwraca Task - nigdy async void.
        [Fact]
        public async Task FromResult_Awaited_ReturnsValue()
        {
            int result = await Task.FromResult(5);
            Assert.Equal(5, result);
        }
    }
}
