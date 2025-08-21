using Demo.Abstraction;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Abstraction
            //     Shape shape = new Circle(5, 0);
            //     shape.Area();
            //     shape.Perimeter(); // This will not work as Perimeter is not implemented in Circle
            //                        // shape.Draw(); // This will not work as Draw is not a method of Shape 
            //     //shape.Draw(); // This will not work as Draw is not a method of Shape




            //    Circle circle = new Circle(5, 0);
            //    circle.Area();  
            //    circle.Perimeter(); 
            //    circle.Draw();  
            //    Console.WriteLine(circle);    


            //    Rectangle rectangle = new Rectangle(5, 10);
            //    rectangle.Area();   
            //    rectangle.Perimeter();  

            //    Console.WriteLine(rectangle);   

            //    IDrawTwoD drawTwoD = new Rectangle(5,6);

            //    drawTwoD.Draw(); // Calls the Draw method of Rectangle as it implements IDrawTwoD

            //    IDrawThreeD drawThreeD = new Rectangle(5, 6);   
            //    drawThreeD.Draw();
            //    // Calls the Draw method of Rectangle as it implements IDrawThreeD



            #endregion


        }
    }
}
