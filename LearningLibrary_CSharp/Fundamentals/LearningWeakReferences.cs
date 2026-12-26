using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  Słaba referencja pozwala korzystać z obiektu, ale nie chroni go przed Garbage Collectorem.
     *  Zastosowanie: cache dużych obiektów, które da się odtworzyć.
     *
     *  Zwykła (silna) referencja utrzymuje obiekt przy życiu tak długo, jak jest osiągalna.
     */
    public class LearningWeakReferences : IDemo
    {
        private WeakReference<byte[]> _cache = new(null);

        public void Demo()
        {
            DoStrongReferenceExample();
            DoCollectedExample();
            DoCacheExample();
        }

        private void DoStrongReferenceExample()
        {
            byte[] strong = new byte[1024];
            WeakReference weak = new(strong); // starsza wersja, bez typu generycznego

            GC.Collect(); // wywoływane ręcznie tylko na potrzeby przykładu
            Console.WriteLine($"Alive with strong reference: {weak.IsAlive}");

            GC.KeepAlive(strong); // do tego miejsca strong na pewno uchodzi za używane
        }

        private void DoCollectedExample()
        {
            WeakReference<byte[]> weak = CreateWeakReference();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            Console.WriteLine($"Alive without strong reference: {weak.TryGetTarget(out _)}");
        }

        // Osobna metoda bez inliningu, żeby w metodzie wywołującej nie została ukryta silna referencja.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private WeakReference<byte[]> CreateWeakReference()
        {
            return new WeakReference<byte[]>(new byte[1024]);
        }

        private void DoCacheExample()
        {
            byte[] first = GetData();
            byte[] second = GetData();
            Console.WriteLine($"Same instance from cache: {ReferenceEquals(first, second)}");
        }

        private byte[] GetData()
        {
            // TryGetTarget od razu daje silną referencję. Sprawdzanie IsAlive, a potem czytanie Target
            // jest błędem - GC może zadziałać pomiędzy.
            if (_cache.TryGetTarget(out byte[] data))
            {
                return data;
            }

            Console.WriteLine("Loading data");
            data = new byte[1024];
            _cache.SetTarget(data);
            return data;
        }
    }
}
