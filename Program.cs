using System.Drawing;

namespace area_of_triangle__square_and_rectangle
{
    internal class Program
    {
      
        static void Main(string[] args)
        {
            Console.WriteLine("Today we are going to get the area of Triangle, Square and Rectangle!");
        ;
            int choice = 0;

            while (choice != 4)
            {


                // menu for the user to choose from. and an exit option.
                Console.WriteLine("============ AREA MENU ============");
                Console.WriteLine("1. Triangle");
                Console.WriteLine("2. Square");
                Console.WriteLine("3. Rectangle");
                Console.WriteLine("4. Exit");

                // getting the user's choice.
                Console.Write("Enter choice: ");
                choice = Convert.ToInt32(Console.ReadLine());
                // start of the switch case so that the user can choose what shape to calculate the area for.
                switch (choice)
                {
                    case 1:
                        Triangle();
                        break;

                    case 2:
                        Square();
                        break;

                    case 3:
                        Rectangle();
                        break;

                    case 4:
                        return; // go back to the menu.

                        // static is so that the methods can be called without creating an instance of the class.
                        //void is so that the methods do not return any value.
                        // triangle area calculation method
                        static void Triangle()
                        {
                            Console.WriteLine("Enter the base of the triangle: ");
                            float baseOfTriangle = Convert.ToSingle(Console.ReadLine());
                            Console.WriteLine("Enter the height of the triangle: ");
                            float heightOfTriangle = Convert.ToSingle(Console.ReadLine());
                            // 0.5 * base * height
                            float areaOfTriangle = 0.5f * baseOfTriangle * heightOfTriangle;
                            Console.WriteLine("The area of the triangle is: " + areaOfTriangle);
                        }

                        // square area calculation method
                        static void Square()
                        {
                            Console.WriteLine("Enter the side of the square: ");
                            float sideOfSquare = Convert.ToSingle(Console.ReadLine());
                            // side * side
                            float areaOfSquare = sideOfSquare * sideOfSquare;
                            Console.WriteLine("The area of the square is: " + areaOfSquare);
                        }

                        // rectangle area calculation method
                        static void Rectangle()
                        {
                            Console.WriteLine("Enter the length of the rectangle: ");
                            float lengthOfRectangle = Convert.ToSingle(Console.ReadLine());
                            Console.WriteLine("Enter the width of the rectangle: ");
                            float widthOfRectangle = Convert.ToSingle(Console.ReadLine());
                            // length * width
                            float areaOfRectangle = lengthOfRectangle * widthOfRectangle;
                            Console.WriteLine("The area of the rectangle is: " + areaOfRectangle);

                            
                        }
                }
            }
        }
    }
}
