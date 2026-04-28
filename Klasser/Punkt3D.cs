using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Punkt.Klasser
{
    public class Punkt3D : Punkt2D
    {
        private double z;

        public double Z
        {
            get { return z; }
            set { z = value; }
        }
        public Punkt3D(double x, double y, double z) : base(x, y)
        {
            this.Z = z;
        }

        // I metoden herunder laves der operator overload (samme princip som med 
        // function/method overload) på operatoren + for klassen her : Punkt3D.
        // Når der er tale om operator overload, skal det være en static metode,
        // og den skal returnere et objekt af den klasse, som operatoren overloades for.
        public static Punkt3D operator +(Punkt3D p1, Punkt3D p2)
        {
            return new Punkt3D(p1.X + p2.X, p1.Y + p2.Y, p1.Z + p2.Z);
        }

        public override double AfstandTilOrigo()
        {
            return (Math.Sqrt(Math.Pow(base.AfstandTilOrigo(), 2) + Z * Z));
            //return Math.Sqrt(x * x + y * y + z * z);
        }

        public override string ToString()
        {
            return $"Koordinaterne for dette punkt (x; y; z) er : ({x}; {y}; {z}). Afstand til Origo er : {this.AfstandTilOrigo():F2}";
        }
    }
}
