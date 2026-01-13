using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Net;
using Microsoft.Xna.Framework.Storage;
using Labirinto.Helpers;
namespace Labirinto
{
    /// <summary>
    /// This is the main type for your game
    /// </summary>
    public class Labirinto : Microsoft.Xna.Framework.Game
    {
        #region constantes
        private const int NumBlocos = 60;
        private const int Width = 640;
        private const int Height = 640;
        private const int NumLinhas = 16;
        private const int NumColunas = 16;
        #endregion


        #region Variáveis
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        Texture2D bloco, pacman, fant3, perdeu;
        Boolean[,] posBloco = new Boolean[NumLinhas, NumColunas],
            posPacMan = new Boolean[NumLinhas, NumColunas],
            posFant3 = new Boolean[NumLinhas, NumColunas];
        bool perdeuok = false;
        #endregion

        #region Construtor
        public Labirinto()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            graphics.PreferredBackBufferWidth = Width;
            graphics.PreferredBackBufferHeight = Height;

            graphics.IsFullScreen = false;
            //graphics.GraphicsDevice.

            Window.Title = "Labirinto";

            graphics.ApplyChanges();

            base.Initialize();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            bloco   = Content.Load<Texture2D>("Bloco2");
            pacman  = Content.Load<Texture2D>("pacman");
            fant3   = Content.Load<Texture2D>("fant3");
            perdeu  = Content.Load<Texture2D>("perdeu");


            #region Cria a lateral do Labirinto
            for (int i = 0; i < NumColunas; i++)
            {
                posBloco[0, i] = true;
                posBloco[NumLinhas -1, i] = true;
            }
            for (int i = 0; i < NumLinhas; i++)
            {
                posBloco[i, 0] = true;
                posBloco[i, NumColunas - 1] = true;
            }
            #endregion


            #region Gera os blocos do labirinto
            int x = 0, y = 0;
            for (int i = 0; i < NumBlocos; i++)
            {
                while (true)
                {
                    x = RandomHelper.GetRandomInt(1, NumColunas - 1);
                    y = RandomHelper.GetRandomInt(1, NumLinhas - 1);
                    #region Bloco Central
                    if (posBloco[x, y] == false)
                    {
                        posBloco[x, y] = true;
                        if (TesteSaidaBloco(posBloco, x + 1, y) &&
                            TesteSaidaBloco(posBloco, x - 1, y) &&
                            TesteSaidaBloco(posBloco, x, y + 1) &&
                            TesteSaidaBloco(posBloco, x, y - 1))
                            break;
                        else
                            posBloco[x, y] = false;
                    }
                    #endregion
                }
                posBloco[x, y] = true;
            }
            #endregion

            #region Coloca o pacman
            
            while(true)
            {
                x = RandomHelper.GetRandomInt(1, NumColunas - 1); 
                y = RandomHelper.GetRandomInt(1, NumLinhas - 1);
                if (posBloco[x,y] == false)
                {
                    posPacMan[x, y] = true;
                    break;
                }
            }
            
            #endregion


            #region Coloca o fant3

            while (true)
            {
                x = RandomHelper.GetRandomInt(1, NumColunas - 1);
                y = RandomHelper.GetRandomInt(1, NumLinhas - 1);
                if (posBloco[x, y] == false && posPacMan[x, y] == false)
                {
                    posFant3[x, y] = true;
                    break;
                }
            }

            #endregion


        }
        private bool TesteSaidaBloco(bool[,] _posBlocoTeste, int _x, int _y)
        {
            int NumSaidas = 0;
            if (_x < NumColunas - 1)
                if (_posBlocoTeste[_x + 1, _y] == false)
                    NumSaidas += 1;
            if (_x > 1)
                if (_posBlocoTeste[_x - 1, _y] == false)
                    NumSaidas += 1;
            if (_y < NumLinhas - 1)
                if (_posBlocoTeste[_x, _y + 1] == false)
                    NumSaidas += 1;
            if (_y > 1)
                if (_posBlocoTeste[_x, _y - 1] == false)
                    NumSaidas += 1;
            if (NumSaidas >= 2)
                return true;
            else
                return false;
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// all content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            // Allows the game to exit
            if (Keyboard.GetState().IsKeyDown(Keys.Escape) == true)
                this.Exit();

            #region
            if (Keyboard.GetState().IsKeyDown(Keys.Down) == true)
            {
                for (int x = 0; x < NumLinhas - 1; x++)
                {
                    for (int y = 0; y < NumColunas -1; y++)
                    {
                        if (posPacMan[x, y] == true && posBloco[x ,y +1] == false)
                        {
                            posPacMan[x, y] = false;
                            posPacMan[x, y + 1] = true;
                            x = NumLinhas;
                            y = NumColunas;
                        }
                    }
                }
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Up) == true)
            {
                for (int x = 0; x < NumLinhas - 1; x++)
                {
                    for (int y = 0; y < NumColunas - 1; y++)
                    {
                        if (posPacMan[x, y] == true && posBloco[x, y - 1] == false)
                        {
                            posPacMan[x, y] = false;
                            posPacMan[x, y - 1] = true;
                            x = NumLinhas;
                            y = NumColunas;
                        }
                    }
                }
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Right) == true)
            {
                for (int x = 0; x < NumLinhas - 1; x++)
                {
                    for (int y = 0; y < NumColunas - 1; y++)
                    {
                        if (posPacMan[x, y] == true && posBloco[x + 1, y] == false)
                        {
                            posPacMan[x, y] = false;
                            posPacMan[x + 1, y] = true;
                            x = NumLinhas;
                            y = NumColunas;
                        }
                    }
                }
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Left) == true)
            {
                for (int x = 0; x < NumLinhas - 1; x++)
                {
                    for (int y = 0; y < NumColunas - 1; y++)
                    {
                        if (posPacMan[x, y] == true && posBloco[x -1, y] == false)
                        {
                            posPacMan[x, y] = false;
                            posPacMan[x - 1, y] = true;
                            x = NumLinhas;
                            y = NumColunas;
                        }
                    }
                }
            }
            #endregion
            //// TODO: Add your update logic here
            //for (int x = 0; x < NumLinhas - 1; x++)
            //{
            //    for (int y = 0; y < NumColunas - 1; y++)
            //    {
            //        if (posFant3[x, y] == true)
            //        {
            //            posPacMan[x, y] = false;
            //            posPacMan[x - 1, y] = true;
            //            x = NumLinhas;
            //            y = NumColunas;
            //        }
            //    }
            //}
            

            for (int x1 = 0; x1 < NumLinhas - 1; x1++)
                for (int y1 = 0; y1 < NumColunas - 1; y1++)
                    for (int x2 = 0; x2 < NumLinhas - 1; x2++)
                        for (int y2 = 0; y2 < NumColunas - 1; y2++)
                            if (x1 == x2 && y1 == y2 && posPacMan[x1, y1] == true && posFant3[x2, y2] == true)
                                perdeuok = true;

            if (perdeuok)
            {
                for (int x1 = 0; x1 < NumLinhas; x1++)
                {
                    for (int y1 = 0; y1 < NumColunas; y1++)
                    {
                        posBloco[x1, y1] = false;
                        posPacMan[x1, y1] = false;
                        posFant3[x1, y1] = false;
                    }

                }
            }

            base.Update(gameTime);
        }




        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            graphics.GraphicsDevice.Clear(Color.Black);

            for (int x = 0; x < NumLinhas; x++)
                for (int y = 0; y < NumColunas; y++)
                    if (posBloco[x, y] == true)
                        Sprite.Renderizar(bloco, new Vector2(x * bloco.Width, y * bloco.Height), Color.White);

            for (int x = 0; x < NumLinhas; x++)
                for (int y = 0; y < NumColunas; y++)
                    if (posPacMan[x, y] == true)
                        Sprite.Renderizar(pacman, new Vector2(x * bloco.Width, y * bloco.Height), Color.White);

            for (int x = 0; x < NumLinhas; x++)
                for (int y = 0; y < NumColunas; y++)
                    if (posFant3[x, y] == true)
                        Sprite.Renderizar(fant3, new Vector2(x * bloco.Width, y * bloco.Height), Color.White);

            if (perdeuok)
                Sprite.Renderizar(perdeu, new Vector2((Width / 2) - (perdeu.Width / 2),(Height / 2) - (perdeu.Height / 2)), Color.White);

            Sprite.DrawSprites(Width, Height);
            
            // TODO: Add your drawing code here
            base.Draw(gameTime);
        }
        #endregion
    }
}
