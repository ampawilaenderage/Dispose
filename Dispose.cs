namespace DisposeObj
{
    internal class Dispose
    {
        static void Main()
        {
            // Build base path once
            string basisPfad = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Ordner"));
            string filePath = Path.Combine(basisPfad, "Demo.txt");

            // Create a sample file with some content
            File.WriteAllText(filePath, "Hello, World!");

            Console.WriteLine("=== Using 'using' block ===");

            // Using 'using' block automatically calls Dispose()
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite))
            {
                byte[] data = new byte[5];
                fs.Read(data, 0, data.Length);
                Console.WriteLine("Data read inside using block: " + System.Text.Encoding.UTF8.GetString(data));
            } // Dispose() is called automatically here

            Console.WriteLine("Dispose has been called automatically after 'using' block.");

            Console.WriteLine("\n=== Manual Dispose ===");


            // Manual Dispose
            FileStream fsManual = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite);

            byte[] data2 = new byte[5];
            fsManual.Read(data2, 0, data2.Length);
            Console.WriteLine("Data read before manual Dispose: " + System.Text.Encoding.UTF8.GetString(data2));

            fsManual.Dispose(); // manually call Dispose
            Console.WriteLine("Dispose has been called manually.");

            // Check that the file is closed
            try
            {
                fsManual.WriteByte(100); // This will throw exception because stream is disposed
            }
            catch (ObjectDisposedException ex)
            {
                Console.WriteLine("Exception after using disposed stream: " + ex.Message);
            }

            // Clean up
            File.Delete(filePath);
        }
    }
}
