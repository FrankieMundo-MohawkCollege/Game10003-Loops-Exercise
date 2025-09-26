// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        // Place your variables here:


        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetTitle("loop Test");
            Window.SetSize(400, 400);
            Window.TargetFPS = 60;
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            float offset = 80.0f;
            
            Window.ClearBackground(Color.White);

            for (int i = 0; i < 10; i++)
            {
                Draw.FillColor = Color.Black;
                Draw.LineSize = 0;



                float x = i * 40.0f + 20.0f + offset;

                Draw.Circle(x, 200, 10);
            }
        }
    } 

}
