using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace graphingcalculatortest2
{
    public class Calculate
    {
        public List<Vector2> points = new List<Vector2>();

        public Calculate(Func<double, double> f)
        {
            double x = -500;
            double y = 0;
            for (int i = -500; i < 500; i++)
            {
                x = i;
                y = f(i);
                points.Add(new Vector2((float)x, (float)y));
            }
        }
    }
}
