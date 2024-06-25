//########################################################
//###############
//07 Miles to KM

//Read in a number of miles (double) and convert it to KM.
//Only show 2 decimal digits for the result in KM. (check the cheatsheet!)

//Conversion-- > km = miles * 1.609344

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem
//- If the amount of miles is negative or any other exception --> 'crazy input'



//Input/Output
//input:
//789.32
//output:
//1270.29 KM

//input:
//seventeen.three
//output:
//converting problem


//########################################################
//###############
//07 Words

//Select words consisting only of letters in a certain file
//(already in CodeGrade files.zip Download files.zip) of a certain length that also contain specific characters. Read the file first, then the characters, and finally the number of characters. Print each unique word that meets the conditions.

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- FileNotFound exception-- > 'file not found'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//ColdPlay.txt
//the
//5
//output:
//heart death there teeth those other their three earth chest white these theme neath threw theon thief 


//input:
//CardiC.txt
//az
//7
//output:
//file not found


//########################################################
//###############
//07 Selective sum

//Read in an amount of integers, split by a space. Next, give a starting point and an endpoint.
//The numbers in between (including the start and endpoint) need to be added together and printed out.

//Example:
//10 20 30 45 51
//2
//4
//-------------------- -
//95-- > 20 + 30 + 45
//The number 2 indicates the second number and the number 4 the 4th number. So keep this in account when finding your index.

//Make your program as bulletproof as possible and print out clear error messages, according to this list:

//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- IndexOutOfRangeException-- > 'index out of range'
//- Any other exception --> 'crazy input'


//Input/Output
//input:
//7 28 39 17 2 5 9
//5
//7
//output:
//16


//input:
//3 9 2 1.7 8 5 4
//1
//5
//output:
//converting problem

//########################################################
//###############
//07 Calculator

//Create a calculator that can perform + - * / % . The calculator should always be made with doubles.
//The result should be printed as follows --> Result: ...

//Make your program as bulletproof as possible and print out clear error messages, according to this list:

//-Format exception-- > 'converting problem'
//- DivideByZeroException-- > 'cannot divide by zero'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//2.8
//*
//3.9
//output:
//Result: 10.92


//input:
//seventeen
///
//6.2
//output:
//converting problem

//########################################################
//###############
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

//########################################################
//###############
//07 Caesar
//Read in a number (how many places to shift) and a word (only consisting of alphabetical characters) and output the encrypted word. 

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- Any other exception --> 'crazy input'


//Input/Output
//input:
//2
//sugar
//output:
//UWICT

//input:
//3
//SUGAR 321
//output:
//crazy input

//########################################################
//###############
//07 Sum

//Read in an integer N and find the sum of all squared integers between 1 and N (exclusive).

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem
//- Overflow exception-- > 'too big for this type'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//85
//output:
//201110

//input:
//3.2
//output:
//converting problem

//########################################################
//###############
//07 Product

//Read in a positive integer N and find the minimal positive integer Q so that the product of the digits of Q is equal to N.
//E.g.: If I want to get 21 (like the first input) I have to find the lowest possible positive number in which I multiply the digits to get 21 --> in this case 37, because 3 * 7 = 21

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//17.8
//output:
//converting problem

//input:
//42
//output:
//67
//########################################################
//###############