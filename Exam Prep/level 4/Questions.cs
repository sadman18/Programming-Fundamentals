//04 Harmonic series

//Read in a nonnegative integer n and print out the n terms of the harmonic series and their sum
//(round to five digits).
//The harmonic series is a series starting at 1 and going to infinity of 1/n: 1 + 1 / 2 + 1 / 3...



//Input / Output
//input:
//7
//output:
//1 / 1 + 1 / 2 + 1 / 3 + 1 / 4 + 1 / 5 + 1 / 6 + 1 / 7
//sum = 2.59286

//input:
//3
//output:
//1 / 1 + 1 / 2 + 1 / 3
//sum = 1.83333

//###############################################################
//Question: Sum of Odd Numbers

//Write a C# program that reads a positive integer 'n' and calculates the sum of the first 'n' odd numbers.
//    Display the series and the sum, rounded to four decimal places.

//Input:
//5
//Output:
//1 + 3 + 5 + 7 + 9
//Sum = 25.0000

//Input:
//8
//Output:
//1 + 3 + 5 + 7 + 9 + 11 + 13 + 15
//Sum = 64.0000



//###############################################################
//04 Roman to decimal

//Read in a roman numeral n and convert it to a decimal number. (M = 1000, D = 500, C = 100, L = 50, X = 10, V = 5 and I = 1)

//Example: n = DXII-- > 500 + 10 + 1 + 1 = 512
//(tip: work with the length of a word and ElementAt() and if it fails to compile in CodeGrade, add using System.Linq at the top.)



//Input / Output
//input:
//CCLXXVI
//output:
//276

//input:
//MMCCCLXVIII
//output:
//2368


//###############################################################
//Question: Reverse a String

//Write a C# program that takes a string as input and outputs the reverse of that string. Implement error handling to display a message if the input is empty.

//Input/Output:

//Input:
//Hello
//Output:
//olleH

//Input:
//abc123
//Output:
//321cba

//Input:
//(empty string)
//Output:
//Error: Input string is empty.




//###############################################################
//04 Prime numbers

//Read in a number n and print all prime numbers between 2 and n. (when n < 2 print out 'crazy input'). A prime number is an integer larger than 1, which has only 2 divisors: 1 and itself.

//https://en.wikipedia.org/wiki/Prime_numberLinks to an external site.

//Input / Output
//input:
//27
//output:
//2 3 5 7 11 13 17 19 23

//input:
//16
//output:
//2 3 5 7 11 13



//###############################################################
//04 Mix it up!

//Read in two strings and create a new word by mixing both strings.
//Start with the longest word and alternately take a character of both words until all characters are used in the mix.
//(tip: work with the length of a word and ElementAt())
//Next to using System; at the top of your code, you might also have to include using System.Linq;

//Input / Output
//input:
//Taylor
//Swift
//output:
//TSawyilfotr

//input:
//<312>
//DancinG
//output:
//D<a3n1c2i>nG


//###############################################################
//04 Factorial

//Read in a nonnegative integer n (if not, print out 'crazy input') and calculate its factorial n!
//. The factorial formula is given by n! = 1 * 2 * 3 * ... *n

//Some examples:
//0! = 1
//1! = 1
//2! = 1 * 2 = 2
//3! = 1 * 2 * 3 = 6...



//Input / Output
//input:
//4
//output:
//24

//input:
//9
//output:
//362880


//###############################################################

//04 BigOrSmallPond

//Read in a value that will determine the depth of a pond. If the pond is 4 deep, the bottom will be at that 4th level.
//Tip: try to look for patterns and don't be afraid to split this up into sections.




//Input / Output
//input:
//5
//output:
//0 ~~~~~~~~0
//0 0 ~~~~~~0 0
//0 0 0 ~~~~0 0 0
//0 0 0 0 ~~0 0 0 0
//0 0 0 0 0 0 0 0 0 0

//input:
//3
//output:
//0 ~~~~0
//0 0 ~~0 0
//0 0 0 0 0 0

////###############################################################
//04 Floyd's triangle

//Read in a number a lines and print out the triangle of Floyd!
//https://en.wikipedia.org/wiki/Floyd%27s_triangle Links to an external site.


//Input / Output
//input:
//7
//output:
//1
//2 3
//4 5 6
//7 8 9 10
//11 12 13 14 15
//16 17 18 19 20 21
//22 23 24 25 26 27 28

//input:
//4
//output:
//1
//2 3
//4 5 6
//7 8 9 10 


////###############################################################
//04 Even Steven

//Read in two integers, and multiply all even numbers between those two (including bounds).

//Input / Output
//input:
//12
//3
//output:
//23040

//input:
//1
//8
//output:
//384

////###############################################################
//04 Largest
//Read in a series of numbers (stop when you reach 'X') and print out the largest element.

 
//Input/Output
//input:
//-28
//19
//37
//508
//- 302
//X
//output:
//508

//input:
//-20
//- 30
//- 45
//- 81
//X
//output:
//-20


