
using System;
public class Array
{
    public void DisplayMarks()
    {
        // 2D Array
        int[,] marks = new int[3, 3]
        {
            { 80, 75, 90 },
            { 85, 90, 88 },
            { 70, 65, 80 }
        };

        // Display Array
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write(marks[i, j] + " ");
            }

            Console.WriteLine();
        }
    }
}
