using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals.Grouping
{
    /*
     *  ArrayPool pozwala wypożyczać tablice zamiast alokować nowe, co odciąża Garbage Collector.
     *  Opłaca się przy częstym używaniu dużych, krótko żyjących buforów.
     *
     *  https://adamsitnik.com/Array-Pool/
     */
    public class LearningArrayPools : IDemo
    {
        public void Demo()
        {
            DoRentAndReturnExample();
            DoClearArrayExample();
        }

        private void DoRentAndReturnExample()
        {
            const int needed = 1000;
            int[] buffer = ArrayPool<int>.Shared.Rent(needed);
            try
            {
                // Pula może zwrócić tablicę WIĘKSZĄ niż żądana, więc nie wolno polegać na buffer.Length.
                Console.WriteLine($"Needed: {needed}, rented: {buffer.Length}");

                // Zawartość nie musi być wyzerowana - mogą to być dane poprzedniego użytkownika.
                Span<int> data = buffer.AsSpan(0, needed);
                data.Fill(1);

                int sum = 0;
                foreach (int number in data)
                {
                    sum += number;
                }
                Console.WriteLine($"Sum: {sum}");
            }
            finally
            {
                // Po zwrocie nie wolno już używać tej tablicy ani zwracać jej drugi raz.
                ArrayPool<int>.Shared.Return(buffer);
            }
        }

        private void DoClearArrayExample()
        {
            // Własna pula, niezależna od Shared.
            ArrayPool<char> pool = ArrayPool<char>.Create(maxArrayLength: 1024, maxArraysPerBucket: 10);

            char[] secret = pool.Rent(16);
            "password".AsSpan().CopyTo(secret);

            // clearArray: true - czyści dane wrażliwe (i referencje, które blokowałyby GC).
            pool.Return(secret, clearArray: true);
            Console.WriteLine($"Cleared: {secret[0] == '\0'}"); // odczyt po zwrocie tylko na potrzeby przykładu
        }
    }
}
