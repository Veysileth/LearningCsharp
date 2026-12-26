using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  IDisposable - natychmiastowe zwolnienie zasobów, którymi nie zarządza Garbage Collector:
     *  plików, połączeń z bazą, gniazd sieciowych. Obiekt, który sam utworzyłeś, powinieneś też sam zwolnić.
     */
    public class LearningDisposable : IDemo
    {
        public void Demo()
        {
            DoUsingStatementExample();
            DoUsingDeclarationExample();
            DoExceptionExample();
            DoUseAfterDisposeExample();
            DoAsyncDisposableExample().GetAwaiter().GetResult();
        }

        private void DoUsingStatementExample()
        {
            using (Resource resource = new("A"))
            {
                resource.Use();
            } // tutaj wywoła się Dispose

            // Kompilator zamienia using na:
            Resource manual = new("B");
            try
            {
                manual.Use();
            }
            finally
            {
                manual?.Dispose();
            }
        }

        private void DoUsingDeclarationExample()
        {
            // Bez klamer (C# 8): zwolnienie na końcu metody, w odwrotnej kolejności.
            using Resource first = new("first");
            using Resource second = new("second");
            Console.WriteLine("End of method");
        }

        private void DoExceptionExample()
        {
            try
            {
                using Resource resource = new("C");
                throw new InvalidOperationException();
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Disposed before catch");
            }
        }

        private void DoUseAfterDisposeExample()
        {
            Resource resource = new("D");
            resource.Dispose();
            resource.Dispose(); // wielokrotne wywołanie musi być bezpieczne
            try
            {
                resource.Use();
            }
            catch (ObjectDisposedException e)
            {
                Console.WriteLine(e.GetType().Name);
            }
        }

        private async Task DoAsyncDisposableExample()
        {
            // Gdy samo zamknięcie wymaga I/O, np. dosłania danych.
            await using AsyncResource resource = new();
            Console.WriteLine("Using async resource");
        }

        // sealed + tylko zarządzane zasoby = wystarczy prosta wersja.
        private sealed class Resource : IDisposable
        {
            private readonly string _name;
            private bool _disposed;

            public Resource(string name) => _name = name;

            public void Use()
            {
                if (_disposed) throw new ObjectDisposedException(_name);
                Console.WriteLine($"Using {_name}");
            }

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                Console.WriteLine($"Disposed {_name}");
            }
        }

        private sealed class AsyncResource : IAsyncDisposable
        {
            public async ValueTask DisposeAsync()
            {
                await Task.Delay(1);
                Console.WriteLine("Disposed async resource");
            }
        }

        // Pełny wzorzec - dla klas, po których można dziedziczyć i które trzymają zasoby niezarządzane.
        // W praktyce zasób niezarządzany lepiej opakować w SafeHandle, wtedy finalizator jest zbędny.
        private class FullPatternResource : IDisposable
        {
            private bool _disposed;

            public void Dispose()
            {
                Dispose(disposing: true);
                GC.SuppressFinalize(this); // zasoby już zwolnione, finalizator niepotrzebny
            }

            protected virtual void Dispose(bool disposing)
            {
                if (_disposed) return;
                if (disposing)
                {
                    // Zasoby zarządzane. W finalizatorze nie wolno ich dotykać, bo mogły już zostać sprzątnięte.
                }
                // Zasoby niezarządzane.
                _disposed = true;
            }

            ~FullPatternResource() => Dispose(disposing: false);
        }
    }
}
