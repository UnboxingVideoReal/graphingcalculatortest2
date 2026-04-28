using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace boxMos_Graph
{
    public static class Calculate
    {

        public static List<Vector2> CreateTable(Func<double, double> f)
        {
            List<Vector2> points = new List<Vector2>();

            double x = -500;
            double y = 0;
            for (int i = -500; i < 500; i++)
            {
                x = i;
                y = f(i);
                if (!double.IsNaN(y))
                {
                    points.Add(new Vector2((float)x, (float)y));

                }
            }

            return points;
        }
    }
}
