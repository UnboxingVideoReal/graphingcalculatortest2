using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SharpDX.Direct3D9;
using SpriteFontPlus;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace boxMos_Graph
{
    public class Main : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private TtfFontBakerResult ncm;
        public SpriteFont font;
        private int start = 0;
        public static string written = "";
        private Keys previousKey = Keys.None;

        private Texture2D pixelTexture;

        public float Width;
        public float Height;
        

        public List<Vector2> pointss;
        public bool runningFunction = false;
        public static bool errorcaught = false;

        private bool stillShowIt = false;
        private string presse;
        private bool shiftUpper = false;
        private bool writingUpper = false;
        public bool capslock;

        public Vector2 whereisthecamera = Vector2.Zero;


        public float zoom = 1f;

        public Main()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            Width = (float)GraphicsDevice.Viewport.Width / 2;
            Height = (float)GraphicsDevice.Viewport.Height / 2;

            base.Initialize();
        }

        protected override void LoadContent()
        {

            using (var str = File.OpenRead("Content/New Computer Modern.ttf"))
            {
                ncm = TtfFontBaker.Bake(str,
                    32,
                    1024,
                    1024,
                    [
                        CharacterRange.BasicLatin,
                    CharacterRange.Latin1Supplement,
                    CharacterRange.LatinExtendedA,
                    CharacterRange.Cyrillic, ]
                );

            }
            font = ncm.CreateSpriteFont(GraphicsDevice);

            pixelTexture = Content.Load<Texture2D>("pixel");

            _spriteBatch = new SpriteBatch(GraphicsDevice);
            // TODO: use this.Content to load your game content here
        }


        protected override void Update(GameTime gameTime)
        {

            // exiting & set up key array
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                Exit();
            }
            Keys[] key = Keyboard.GetState().GetPressedKeys();
            capslock = Keyboard.GetState().CapsLock;
            TypeFunction(key);
            // TODO: Add your update logic here
            base.Update(gameTime);
        }

        public void TypeFunction(Keys[] pressedKeys)
        {
            // typing stuff
            if (pressedKeys.Length > 0)
            {
                if (pressedKeys[0] != previousKey)
                {
                    start = 0;
                }

                if (start == 0 || start >= 30)
                {
                    if (errorcaught == true)
                    {
                        written = "";
                        errorcaught = false;
                    }
                    else
                    {
                        written = /*"System.Math.Pow(x, 2)"*/written;
                        presse = pressedKeys[0].ToString().ToLower().Replace("d0", "0").Replace("d1", "1").Replace("d2", "2").Replace("d3", "3").Replace("d4", "4").Replace("d5", "5").Replace("d6", "6").Replace("d7", "7").Replace("d8", "8").Replace("d9", "9").Replace("space", " ").Replace("oemcomma", ",").Replace("oemperiod", ".").Replace("oemquestion", "/").Replace("oemsemicolon", ";").Replace("oemquotes", "'").Replace("oemplus", "=").Replace("oemminus", "-").Replace("oemopenbrackets", "[").Replace("oemclosebrackets", "]").Replace("oempipe", "\\").Replace("oemtilde", "`").Replace("tab", "\t");


                        if (previousKey == Keys.LeftShift || previousKey == Keys.RightShift)
                        {
                            shiftUpper = true;
                            switch (presse)
                            {
                                case "1":
                                    presse = "!";
                                    break;
                                case "2":
                                    presse = "@";
                                    break;
                                case "3":
                                    presse = "#";
                                    break;
                                case "4":
                                    presse = "$";
                                    break;
                                case "5":
                                    presse = "%";
                                    break;
                                case "6":
                                    presse = "^";
                                    break;
                                case "7":
                                    presse = "&";
                                    break;
                                case "8":
                                    presse = "*";
                                    break;
                                case "9":
                                    presse = "(";
                                    break;
                                case "0":
                                    presse = ")";
                                    break;
                                case "-":
                                    presse = "_";
                                    break;
                                case "=":
                                    presse = "+";
                                    break;
                                case "'":
                                    presse = "\"";
                                    break;
                                case ",":
                                    presse = "<";
                                    break;
                                case ".":
                                    presse = ">";
                                    break;
                                case "/":
                                    presse = "?";
                                    break;
                            }
                        }
                        else
                        {
                            shiftUpper = false;
                        }
                        switch (presse)
                        {
                            case "enter":
                                if (written.StartsWith("zoom = ") || written.StartsWith("zoom="))
                                {
                                    float wawa = 0;
                                    float.TryParse(written.Substring(written.LastIndexOf("=") + 1), out wawa);
                                    zoom = wawa;
                                }
                                else
                                {
                                    runningFunction = true;
                                    stillShowIt = false;
                                }
                                break;
                            case "back":
                                if (written.Length >= 1)
                                {
                                    written = written.Remove(written.Length - 1, 1);

                                }
                                break;
                            case "capslock":
                                break;
                            case "left":
                                whereisthecamera.X += 2;
                                break;
                            case "right":
                                whereisthecamera.X -= 2;
                                break;
                            case "up":
                                whereisthecamera.Y += 2;
                                break;
                            case "down":
                                whereisthecamera.Y -= 2;
                                break;

                        }
                        if (presse != "capslock" && presse != "back" && presse != "enter" && presse != "rightshift" && presse != "leftshift" && presse != "leftcontrol" && presse != "rightcontrol" && presse != "left" && presse != "right" && presse != "up" && presse != "down")
                        {
                            if (capslock || shiftUpper)
                            {
                                written = written + presse.ToUpper();
                            }
                            else
                            {
                                written = written + presse.ToLower();
                            }
                        }

                        start += 1;
                    }
                }
                else
                {
                    start++;
                }
                previousKey = pressedKeys[0];
            }
            else
            {
                previousKey = Keys.None;
            }
        }

        public static string ShortcutFunction(string functionincsharp)
        {
            string newfunction;
            if (functionincsharp != null)
            {
                newfunction = functionincsharp.Replace("Math", "System.Math");
            }
            else
            {
                newfunction = "x";
            }
            return newfunction;
        }
        public static async Task<List<Vector2>> FunctionToVectors(string written)
        {
            var wawa = ShortcutFunction(written);
            //var tree = CSharpSyntaxTree.ParseText("x => " + wawa + ";");
            //var compi = 
            List<Vector2> yea = new List<Vector2>();
            //if (tree.GetDiagnostics().Any())
            //{
            //    var f = await CSharpScript.EvaluateAsync<Func<double, double>>("x => x");
            //    yea = new Calculate(f).points;
            //    var errorlist = tree.GetDiagnostics().ToList();
            //    Main.written = errorlist[errorlist.FindIndex(s => s.Severity == DiagnosticSeverity.Error)].ToString();
            //}
            //else
            //{
            try
            {
                var f = await CSharpScript.EvaluateAsync<Func<double, double>>("x => " + wawa);
                yea = new Calculate(f).points;

            }
            catch (Exception ex)
            {
                var f = await CSharpScript.EvaluateAsync<Func<double, double>>("x => x");
                yea = new Calculate(f).points;
                Main.written = ex.ToString();
                errorcaught = true;
            }
            //}

            return yea;
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);
            _spriteBatch.Begin();
            _spriteBatch.DrawString(font, $"zoom = {zoom}", new Vector2(10, (Height * 2) - 30), Color.Black);

            bool yea = ((int)(gameTime.TotalGameTime.TotalSeconds / 1)) % 2 == 0;
            if (yea)
            {
                _spriteBatch.DrawString(font, $"f(x) = {written}|", new Vector2(10, 10), Color.Black);
            }
            else
            {
                _spriteBatch.DrawString(font, $"f(x) = {written}", new Vector2(10, 10), Color.Black);
            }
            float cameraX = whereisthecamera.X;
            float cameraY = whereisthecamera.Y;

            _spriteBatch.Draw(pixelTexture, new Vector2(Width + cameraX, (Height - Height * 3) + cameraY), null, Color.Black, 0f, new Vector2(0, 0), new Vector2(2,Height * 6), SpriteEffects.None, 0f);
            _spriteBatch.Draw(pixelTexture, new Vector2((Width - Width * 3) + cameraX, Height + cameraY), null, Color.Black, 0f, new Vector2(0, 0), new Vector2(Width * 6, 2), SpriteEffects.None, 0f);

            if (runningFunction || stillShowIt)
            {
                float posX1;
                float posY1;
                float posX2;
                float posY2;
                float distanceBetween;

                Vector2 pos1;
                Vector2 pos2;
                float angle;

                if (stillShowIt == false)
                {
                    pointss = FunctionToVectors(written).Result;
                }
                for (int i = 0; i < pointss.Count; i++)
                {
                    posX1 = pointss[i].X * zoom + Width + cameraX;
                    posY1 = -pointss[i].Y * zoom + Height + cameraY;
                    _spriteBatch.Draw(pixelTexture, new Vector2(posX1, posY1), null, Color.Red, 0f, Vector2.Zero, new Vector2(3, 3), SpriteEffects.None, 0f);
                    if (i + 1 < pointss.Count)
                    {
                        posX2 = pointss[i + 1].X * zoom + Width + cameraX;
                        posY2 = -pointss[i + 1].Y * zoom + Height + cameraY;
                        pos1 = new Vector2(posX1, posY1);
                        pos2 = new Vector2(posX2, posY2);
                        distanceBetween = Vector2.Distance(new Vector2(posX1, posY1), new Vector2(posX2, posY2)); // distance between current point and next point
                        angle = (float)(Math.Atan2(pos2.Y - pos1.Y, pos2.X - pos1.X)/* - Math.Atan2(pos2.Y, pos2.X)*/); // find angle between current point and next point
                        _spriteBatch.Draw(pixelTexture, new Vector2(posX1, posY1 ), null, Color.Red, angle, Vector2.Zero, new Vector2(distanceBetween, 2), SpriteEffects.None, 0f);
                    }
                }
                stillShowIt = true;
                runningFunction = false;
            }

            _spriteBatch.End();
        }

    }
}
