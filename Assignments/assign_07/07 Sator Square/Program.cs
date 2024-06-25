//07 Sator Square

//Check if a given 5-by-5 matrix is a sator square.
//The SATOR square is a 5-by-5 matrix containing 5 words that indicate the same thing in all directions (left to right, right to left, top to bottom, bottom to top).

//image.png-- > image.png

//It should work for both capital and regular letters.

//If it does match up you print out: "This is a correct satorsquare", otherwise "This is NOT a correct satorsquare"

//Make your program as bulletproof as possible and print out clear error messages, according to this list:

//-If it contains a number, you forward it to a FormatException. 
//-If any of the arrays in the matrix is longer or shorter than 5, you forward it to an IndexOutOfRangeException.
//- Format exception --> 'you have entered a number or the input is wrong'
//- IndexOutOfRangeException --> 'index out of range or problem with array length'
//- Any other exception --> 'crazy input'

//TIP: use 'throw new ...();' Instead of the ... you can fill in any type of exception
//e.g. When you come across a number in the string you've input. The computer thinks it's part of the string, but we don't want to have a number there.)


//Input/Output
//input:
//R O T a s
//O p e R A
//T E N E T
//a r E P O
//s a t O R
//output:
//This is a correct satorsquare


//input:
//L E B E N
//e h e r e
//b 2 I e 7
//9 R e h E
//N e b E L
//output:
//you have entered a number or the input is wrong



using System;

class SatorSquare
{
    static void Main()
    {
        string[,] matrix = new string[5, 5];

        //for (int i = 0; i < 5; i++)
        //{
        //    for (int j = 0; j < 5; j++)
        //    {
        //        matrix[i,j] = Console.ReadLine();
        //    }
        //}

        matrix[0, 0] = "r";
        matrix[0, 1] = "o";
        matrix[0, 2] = "t";
        matrix[0, 3] = "a";
        matrix[0, 4] = "s";

        matrix[1, 0] = "o";
        matrix[1, 1] = "p";
        matrix[1, 2] = "e";
        matrix[1, 3] = "r";
        matrix[1, 4] = "a";

        matrix[2, 0] = "t";
        matrix[2, 1] = "e";
        matrix[2, 2] = "n";
        matrix[2, 3] = "";
        matrix[2, 4] = "t";

        matrix[3, 0] = "a";
        matrix[3, 1] = "r";
        matrix[3, 2] = "e";
        matrix[3, 3] = "p";
        matrix[3, 4] = "o";

        matrix[4, 0] = "s";
        matrix[4, 1] = "a";
        matrix[4, 2] = "t";
        matrix[4, 3] = "o";
        matrix[4, 4] = "r";

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (matrix[i, j].ToLower() != matrix[4 - i, 4 - j].ToLower())
                {
                    Console.WriteLine("you have entered a number or the input is wrong");
                    Environment.Exit(0);
                }
            }
        }
        Console.WriteLine("This is a correct satorsquare");
        

    }
}

