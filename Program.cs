namespace PixelSkies
{
    public static class Program
    {
        public static void Main()
        {
            try
            {
                new Game().Run();
            }
            catch (Exception ex)
            {
                // Last-resort guard: prints a friendly message instead of a hard crash
                Console.Error.WriteLine("[FATAL] Unhandled error: " + ex.Message);
                Console.Error.WriteLine(ex.StackTrace);
            }
        }
    }
}
