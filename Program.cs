// Write a program that maps variables to a quadrant
// Quadrants go counterclockwise, starting with top right
// ++ is quadrant 1, -+ 2, -- 3, +- 4

int x = 7;
int y = 9;

// Create conditional statements per quadrant

if (x > 0 && y > 0)
{
    Console.WriteLine($"The coordinate point ({x},{y}) lies in the first quadrant.");
}
else if (x < 0 && y > 0)
{
    Console.WriteLine($"The coordinate point ({x},{y}) lies in the second quadrant.");
}
else if (x < 0 && y < 0)
{
    Console.WriteLine($"The coordinate point ({x},{y}) lies in the third quadrant.");
}
else
{
    Console.WriteLine($"The coordinate point ({x},{y}) lies in the fourth quadrant.");
}