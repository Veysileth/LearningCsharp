using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Advanced
{
    /*
     *  File          - proste metody do całych plików (małe pliki)
     *  Stream        - ciąg bajtów czytany po kawałku (duże pliki, sieć, pamięć)
     *  StreamReader  - tekst na strumieniu (dba o kodowanie znaków)
     */
    public class LearningStreams : IDemo
    {
        public void Demo()
        {
            // Path.Combine wstawia separator właściwy dla systemu.
            string directory = Path.Combine(Path.GetTempPath(), "LearningStreams_" + Guid.NewGuid());
            Directory.CreateDirectory(directory);
            try
            {
                string path = Path.Combine(directory, "test.txt");
                DoFileExample(path);
                DoPathExample(path);
                DoReaderWriterExample(path);
                DoFileStreamExample(path);
                DoAsyncExample(path).GetAwaiter().GetResult();
                DoMissingFileExample(directory);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }

            DoMemoryStreamExample();
            DoDecoratedStreamExample();
        }

        private void DoFileExample(string path)
        {
            File.WriteAllText(path, "first\n");             // tworzy lub nadpisuje
            File.AppendAllText(path, "second\nthird\n");

            string[] all = File.ReadAllLines(path);         // cały plik do pamięci
            Console.WriteLine($"Lines: {all.Length}");

            // ReadLines czyta leniwie, linia po linii - nadaje się do dużych plików.
            Console.WriteLine($"First with 'd': {File.ReadLines(path).First(line => line.Contains('d'))}");
        }

        private void DoPathExample(string path)
        {
            Console.WriteLine($"{Path.GetFileName(path)}, {Path.GetFileNameWithoutExtension(path)}, {Path.GetExtension(path)}");
            Console.WriteLine($"Exists: {File.Exists(path)}, size: {new FileInfo(path).Length}");
            Console.WriteLine($"Files: {Directory.EnumerateFiles(Path.GetDirectoryName(path), "*.txt").Count()}");
        }

        private void DoReaderWriterExample(string path)
        {
            // using jest konieczne: bez niego plik zostaje zablokowany, a część danych może się nie zapisać.
            using (StreamWriter writer = new(path, append: false, Encoding.UTF8))
            {
                writer.WriteLine("zażółć");
                writer.WriteLine("gęślą");
            }

            using StreamReader reader = new(path);
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine($"Read: {line}");
            }
        }

        private void DoFileStreamExample(string path)
        {
            using FileStream stream = new(path, FileMode.Create, FileAccess.ReadWrite);
            stream.Write(new byte[] { 1, 2, 3, 4, 5 });
            stream.Position = 0; // powrót na początek

            byte[] buffer = new byte[2];
            int total = 0;
            int read;
            // Read może zwrócić MNIEJ bajtów, niż chcieliśmy. 0 oznacza koniec strumienia.
            while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                total += read;
            }
            Console.WriteLine($"Bytes: {total}");
        }

        private async Task DoAsyncExample(string path)
        {
            await File.WriteAllTextAsync(path, "async text");
            Console.WriteLine(await File.ReadAllTextAsync(path));
        }

        private void DoMissingFileExample(string directory)
        {
            // File.Exists nie wystarcza - plik może zniknąć tuż po sprawdzeniu, więc i tak trzeba obsłużyć wyjątek.
            try
            {
                File.ReadAllText(Path.Combine(directory, "missing.txt"));
            }
            catch (FileNotFoundException e)
            {
                Console.WriteLine($"Missing: {Path.GetFileName(e.FileName)}");
            }
        }

        private void DoMemoryStreamExample()
        {
            using MemoryStream stream = new(Encoding.UTF8.GetBytes("in memory"));
            using StreamReader reader = new(stream);
            Console.WriteLine(reader.ReadToEnd());
        }

        private void DoDecoratedStreamExample()
        {
            // Strumienie można nakładać na siebie - to wzorzec Decorator.
            byte[] data = Encoding.UTF8.GetBytes(new string('a', 1000));
            using MemoryStream output = new();
            using (GZipStream gzip = new(output, CompressionMode.Compress, leaveOpen: true))
            {
                gzip.Write(data);
            } // Dispose dopisuje końcówkę skompresowanych danych

            output.Position = 0;
            using GZipStream decompress = new(output, CompressionMode.Decompress);
            using StreamReader reader = new(decompress);
            Console.WriteLine($"Compressed smaller: {output.Length < data.Length}, restored: {reader.ReadToEnd().Length}");
        }
    }
}
