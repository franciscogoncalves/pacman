#region Using directives
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
#endregion

namespace Labirinto.Helpers
{
    public class RandomHelper
    {

        #region Variáveis
        /// <summary>
        /// Variável estática do tipo Random
        /// </summary>
        /// <returns>objeto do tipo Random</returns>
        public static Random globalRandomGenerator = GenerateNewRandomGenerator();
        #endregion

        #region GenerateNewRandomGenerator
        /// <summary>
        /// 
        /// </summary>
        /// <returns>objeto do tipo Random</returns>
        public static Random GenerateNewRandomGenerator()
        {
            globalRandomGenerator = new Random((int)DateTime.Now.Ticks);
            //globalRandomGenerator = new Random((int)Windows.GetPerformanceCounter());

            return globalRandomGenerator;
        }
        #endregion

        #region Retorna int, float, Vector2 gerados Randomicamentes
        /// <summary>
        /// Método que retornar um inteiro gerado randomicamente
        /// </summary>
        /// <param name="max">valor máximo da randomização</param>
        /// <returns>int gerado radomicamente</returns>
        public static int GetRandomInt(int max)
        {
            return globalRandomGenerator.Next(max);
        }
        /// <summary>
        /// Método que retornar um inteiro gerado randomicamente
        /// </summary>
        /// <param name="max">valor máximo da randomização</param>
        /// <returns>int gerado radomicamente</returns>
        public static int GetRandomInt(int min, int max)
        {
            return globalRandomGenerator.Next(min, max);
        }

        /// <summary>
        /// Método que retornar um float gerado randomicamente
        /// </summary>
        /// <param name="min">valor mínimo da randomização</param>
        /// <param name="max">valor máximo da randomização</param>
        /// <returns></returns>
        public static float GetRandomFloat(float min, float max)
        {
            return (float)globalRandomGenerator.NextDouble() * (max - min) + min;
        }

        /// <summary>
        /// Método que retornar um Vector2 gerado randomicamente
        /// </summary>
        /// <param name="min">valor m[mínimo da randomização</param>
        /// <param name="max">valor máximo da randomização</param>
        /// <returns></returns>
        public static Vector2 GetRandomVector2(int min, int max)
        {
            return new Vector2(
                (GetRandomInt(min, max) * 25),
                (GetRandomInt(min, max) * 25));
        }
        #endregion
    }
}
