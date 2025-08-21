using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Abstraction
{
    public abstract class Shape
    {
        protected Shape(decimal dimin1, decimal dimin2)
        {
            Dimin1 = dimin1;
            Dimin2 = dimin2;
        }

        public decimal Dimin1 { get; set; }
        public decimal Dimin2 { get; set; }

        public abstract void Area();

        public abstract void Perimeter();

    }
   public class Rectangle : Shape , IDrawTwoD ,IDrawThreeD
    {

        public Rectangle(decimal dimin1, decimal dimin2) : base(dimin1, dimin2)
        {
        }
        public override void Area()
        {
            Console.WriteLine($"Area of rectangle is {Dimin1 * Dimin2}");
        }
        public override void Perimeter()
        {
            Console.WriteLine($"Perimeter of rectangle is {2 * (Dimin1 + Dimin2)}");
        }

        void IDrawThreeD.Draw()
        {
            Console.WriteLine(" Drow three Draw");
        }

        void IDrawTwoD.Draw()
        {
            Console.WriteLine(" Drow the Two");
        }
    }
    public class Circle : Shape , IDrawTwoD
    {


        public Circle(decimal dimin1 ,decimal dimin2) : base(dimin1,dimin2)
        {
            // Circle only needs one dimension (radius)
        }
        public override void Area()
        {
            Console.WriteLine($"Area of circle is {3.14M * Dimin1 * Dimin1}");
        }

        public void Draw()
        {
            Console.WriteLine(" Drow the Two");
        }

        public override void Perimeter()
        {
            Console.WriteLine($"Perimeter of circle is {2 * 3.14M * Dimin1}");
        }
    }
    public class  Squar : Shape 

    {

        public Squar(decimal dimin1, decimal dimin2) : base(dimin1, dimin2)
        {
            // Square only needs one dimension (side length)
        }   
        public override void Area()
        {
            Console.WriteLine($"Area of square is {Dimin1 * Dimin1}");
        }
        public override void Perimeter()
        {
            Console.WriteLine($"Perimeter of square is {4 * Dimin1}");
        }




    }


    public interface IDrawTwoD
    {
        void Draw();
    }
    
    public interface IDrawThreeD
    {
        void Draw();
    }   










}     
      
  



