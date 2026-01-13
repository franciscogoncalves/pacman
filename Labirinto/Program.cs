using System;

namespace Labirinto
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main(string[] args)
        {
            using (Labirinto game = new Labirinto())
            {
                game.Run();
            }
        }
    }
}

