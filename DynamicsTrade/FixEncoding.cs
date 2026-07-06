using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        string path = @"Reports\StationExecutionComparison.rdlc";
        string text = File.ReadAllText(path, Encoding.UTF8);

        // Check if corrupted
        if (text.Contains("O\"USO U+"))
        {
            // Reverse the corruption:
            // 1. Get the bytes of the corrupted characters using Windows-1256
            Encoding win1256 = Encoding.GetEncoding(1256);
            byte[] originalBytes = win1256.GetBytes(text);
            
            // 2. Decode the original bytes as UTF-8
            string fixedText = Encoding.UTF8.GetString(originalBytes);
            
            File.WriteAllText(path, fixedText, Encoding.UTF8);
            Console.WriteLine("Successfully restored Arabic text!");
        }
        else
        {
            Console.WriteLine("File does not appear to be corrupted.");
        }
    }
}
