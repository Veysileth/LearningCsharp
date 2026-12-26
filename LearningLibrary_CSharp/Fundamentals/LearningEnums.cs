using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    /*
     *  Typ wyliczeniowy to nazwane stałe liczbowe (domyślnie int, liczone od 0).
     *  Wartość domyślna to zawsze 0, więc warto mieć dla niej sensowną nazwę, np. None lub Unknown.
     */
    public class LearningEnums : IDemo
    {
        public void Demo()
        {
            DoConvertingExample();
            DoParsingExample();
            DoListingExample();
            DoFlagsExample();
        }

        private void DoConvertingExample()
        {
            Status status = Status.Active;
            Console.WriteLine($"{status} = {(int)status}, default: {default(Status)}");

            // Rzutowanie niczego nie sprawdza!
            Status invalid = (Status)100;
            Console.WriteLine($"{invalid}, defined: {Enum.IsDefined(invalid)}");
        }

        private void DoParsingExample()
        {
            Console.WriteLine($"{Enum.TryParse("active", ignoreCase: true, out Status parsed)}: {parsed}");

            // Pułapka: TryParse przyjmie też dowolną liczbę.
            Console.WriteLine($"{Enum.TryParse("100", out Status number)}, defined: {Enum.IsDefined(number)}");
        }

        private void DoListingExample()
        {
            Console.WriteLine(string.Join(", ", Enum.GetValues<Status>()));
            Console.WriteLine(string.Join(", ", Enum.GetNames<Status>()));
        }

        private void DoFlagsExample()
        {
            Permissions permissions = Permissions.Read | Permissions.Write; // dodanie
            Console.WriteLine($"{permissions} = {(int)permissions}");
            Console.WriteLine($"Can write: {permissions.HasFlag(Permissions.Write)}");

            permissions &= ~Permissions.Write;  // usunięcie
            permissions ^= Permissions.Delete;  // przełączenie
            Console.WriteLine(permissions);
        }

        private enum Status
        {
            Unknown = 0,
            Active = 1,
            Blocked = 2
        }

        // Typ bazowy można zmienić. Kolejne flagi zajmują osobne bity: 1, 2, 4, 8...
        [Flags]
        private enum Permissions : byte
        {
            None = 0,
            Read = 1 << 0,
            Write = 1 << 1,
            Delete = 1 << 2,
            All = Read | Write | Delete
        }
    }
}
