#region Using directives
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
#endregion

namespace Labirinto.Helpers
{
    public class Sprite
    {
        #region Variables

        static List<Renderizacao> sprites = new List<Renderizacao>();
        
        static SpriteBatch spriteBatch = null;
        
        #endregion

        #region SpriteToRender helper class
        class Renderizacao
        {
            public Texture2D _textura;
            public Vector2 _vetor2;
            public Color _color;

            public Renderizacao(Texture2D textura, Vector2 vetor2, Color color)
            {
                _textura = textura;
                _vetor2 = vetor2;
                _color = color;
            }
        } 
        #endregion
        
        #region Constructor
        public Sprite()
        {

        }
#endregion

        public static void Renderizar(Texture2D textura, Vector2 vetor2, Color color)
        {
            sprites.Add(new Renderizacao(textura, vetor2, color));
        } // Render(texture)

        #region DrawSprites
		public static void DrawSprites(int width, int height)
		{
			if (sprites.Count == 0)
				return;

			if (spriteBatch == null)
				spriteBatch = new SpriteBatch(sprites[0]._textura.GraphicsDevice);

	
            spriteBatch.Begin(SpriteBlendMode.AlphaBlend,
				SpriteSortMode.BackToFront, SaveStateMode.None);

			foreach (Renderizacao sprite in sprites)
                spriteBatch.Draw(sprite._textura,
                    sprite._vetor2,
                    sprite._color);

			spriteBatch.End();

			sprites.Clear();
		} 
		#endregion
    }
}
