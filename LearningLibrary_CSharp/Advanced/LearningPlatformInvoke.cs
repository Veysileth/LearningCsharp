using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Advanced
{
    /*
     *  Platform Invoke (P/Invoke) - wywoływanie funkcji z natywnych bibliotek (C/C++), np. WinAPI.
     *  - sygnatura musi dokładnie odpowiadać natywnej, bo kompilator tego nie sprawdzi,
     *  - marshalling to konwersja typów między kodem zarządzanym a natywnym (np. string),
     *  - biblioteka jest ładowana dopiero przy pierwszym wywołaniu.
     */
    public class LearningPlatformInvoke : IDemo
    {
        [DllImport("kernel32.dll", EntryPoint = "GetCurrentProcess")]
        internal static extern IntPtr GetCurrentProcessHandle();

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern IntPtr VirtualProtectEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, uint flNewProtect, ref uint lpflOldProtect);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentProcessId();

        // SetLastError = true - zapamiętuje kod błędu, żeby dało się go bezpiecznie odczytać.
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern uint GetFileAttributesW(string fileName);

        // Odpowiednik na Linuksie i macOS.
        [DllImport("libc", EntryPoint = "getpid")]
        private static extern int GetProcessIdUnix();

        [DllImport("this_library_does_not_exist")]
        private static extern void MissingFunction();

        public void Demo()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                DoWindowsExample();
            }
            else
            {
                Console.WriteLine($"Same process id: {GetProcessIdUnix() == Environment.ProcessId}");
            }

            DoMissingLibraryExample();
            DoUnmanagedMemoryExample();
        }

        private void DoWindowsExample()
        {
            Console.WriteLine($"Process handle: {GetCurrentProcessHandle()}"); // pseudouchwyt, zawsze -1
            Console.WriteLine($"Same process id: {GetCurrentProcessId() == Environment.ProcessId}");

            const uint invalidFileAttributes = uint.MaxValue;
            if (GetFileAttributesW("missing_file.txt") == invalidFileAttributes)
            {
                // Funkcje WinAPI nie rzucają wyjątków, tylko zwracają kod błędu.
                int error = Marshal.GetLastWin32Error();
                Console.WriteLine($"Error {error}: {new System.ComponentModel.Win32Exception(error).Message}");
            }
        }

        private void DoMissingLibraryExample()
        {
            try
            {
                MissingFunction();
            }
            catch (DllNotFoundException e) // zła nazwa funkcji to EntryPointNotFoundException
            {
                Console.WriteLine(e.GetType().Name);
            }
        }

        private void DoUnmanagedMemoryExample()
        {
            // Garbage Collector nie zarządza tą pamięcią - trzeba zwolnić ją samemu.
            IntPtr pointer = Marshal.AllocHGlobal(sizeof(int));
            try
            {
                Marshal.WriteInt32(pointer, 123);
                Console.WriteLine($"Unmanaged value: {Marshal.ReadInt32(pointer)}");
            }
            finally
            {
                Marshal.FreeHGlobal(pointer);
            }
        }
    }
}