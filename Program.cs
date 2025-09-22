namespace Labb3_PyramidBuilder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int y, x;

            Console.WriteLine("Börja med att mata in en siffra.");
            int pyramidHeight = int.Parse(Console.ReadLine());

            Console.WriteLine("Skriv det tecken du vill bygga pyramiden med.");
            char pyramidChar = char.Parse(Console.ReadLine());

            Console.WriteLine("Vill du invertera pyramiden? (True/False)");
            bool inverted = bool.Parse(Console.ReadLine());

            Console.WriteLine("Vill du att pyramiden ska vara ihålig? (True/False)");
            bool hollow = bool.Parse(Console.ReadLine());

            Console.WriteLine("Vill du att pyramiden ska byta färg på varannan rad? (True/False)");
            bool colored = bool.Parse(Console.ReadLine());

            if (inverted)
            {
                for (y = pyramidHeight; y > 0; y--)
                {
                    if (colored)
                    {
                        if (y % 2 == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                    }

                    for (x = 1; x <= pyramidHeight - y; x++)
                    {
                        Console.Write(" ");
                    }

                    for (x = 1; x <= 2 * y - 1; x++) //räknar ut hur många * som ska finnas på en rad
                    {
                        if (hollow)
                        {
                            if (x == 1 || x == 2 * y - 1 || y == pyramidHeight)
                            {
                                Console.Write(pyramidChar);
                            }
                            else
                            {
                                Console.Write(" ");
                            }
                        }
                        else
                        {
                            Console.Write(pyramidChar);
                        }
                    }

                    Console.Write("\n");
                }
            }
            else
            {
                for (y = 0; y <= pyramidHeight; y++)
                {
                    if (colored)
                    {
                        if (y % 2 == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                    }

                    for (x = 1; x <= pyramidHeight - y; x++)
                    {
                        Console.Write(" ");
                    }

                    for (x = 1; x <= 2 * y - 1; x++)
                    {
                        if (hollow)
                        {
                            if (x == 1 || x == 2 * y - 1 || y == pyramidHeight)
                            {
                                Console.Write(pyramidChar);
                            }
                            else
                            {
                                Console.Write(" ");
                            }
                        }
                        else
                        {
                            Console.Write(pyramidChar);
                        }
                    }

                    Console.Write("\n");
                }
            }

            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
