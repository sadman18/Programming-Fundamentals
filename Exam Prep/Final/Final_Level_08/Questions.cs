//####################################################################
//####################################################################
//08 Least used longest word

//Read in a file (download files: Boeken.zip Download Boeken.zip, files already in CodeGrade)  and find the least used longest word.

//Make your program as bulletproof as possible, otherwise, print 'crazy input'
//- FileNotFound exception --> 'file not found'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//DeRoos.txt
//output:
//heuvelachtigheid

//input:
//DeStilleKracht.txt
//output:
//tusschenruimten

//####################################################################
//####################################################################
//08 Most used smallest word

//Read in a file (download files: Boeken.zip Download Boeken.zip, files already in CodeGrade)  and find the most used smallest word (at least 2 characters).

//Make your program as bulletproof as possible, otherwise, print 'crazy input'
//- FileNotFound exception --> 'file not found'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//DeVolmaakte.txt
//output:
//de

//input:
//LoremIpsum.txt
//output:
//in


//####################################################################
//####################################################################

//08 Emordnilap

//An emordnilap is a word that results in a different existing word when it is reversed! Read in a sentence and print out a sorted distinct (no duplicates!) list of all emordnilap-words! Check the reverse word through the English word file (english.txt Download english.txt).

//Make your program as bulletproof as possible, otherwise, print 'crazy input'
//- Format exception --> 'converting problem'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//The reward of a work is to have produced it.
//output:
//is it of reward

//input:
//Be the person your dog thinks you are.
//output:
//are be dog

//####################################################################
//####################################################################

//08 Fill up the dictionary

//Read in a key-value pair. Both are integers and the keys always go from 1 to 9. There's one key-value pair missing. Print out the missing key and the value based on the pattern of integers provided in the other pairs.

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- Any other exception --> 'crazy input'



//Input/Output
//input:
//1 - 5 2 - 10 3 - 15 5 - 25 6 - 30 7 - 35 8 - 40 9 - 45
//output:
//4 - 20

//input:
//1 - 7 3 - 21 4 - 28 5 - 35 6 - 42 7 - 49 8 - 56 9 - 63
//output:
//2 - 14

////####################################################################
////####################################################################

//08 Out with odd

//Write a program to remove from a sequence all the integers, which appear an odd number of times.

//Make your program as bulletproof as possible and print out clear error messages, according to this list:
//-Format exception-- > 'converting problem'
//- Overflow exception-- > 'too big for this type'
//- Any other exception --> 'crazy input'



//Input/Output
//input
//4 2 2 5 2 3 2 3 1 5 2 6 6 6
//output
//5 3 3 5

//input
//3 5 1 7 6 6 2 1 3 5 3 1 3
//output
//3 5 6 6 3 5 3 3

//#################################


//Q2 - Kaprekar number
//A Kaprekar number is a number whose square when divided into two parts the sum of those parts is equal to the original number and none of the parts has value 0.

//Input
//45

//Output 
//45 is a Kaprekar number, because square of 45 is 2025, and 20 + 25 = 45

//Input
//105

//Output
//105 is a not a Kaprekar number, because square of 105 is 11025, and 110 + 25 != 105


//#################################
//Q3 - Converting a string of binaries to array of  occurences

//Input
//1,1,0,1,0,0,1,1,1

//Output
//[2,1,3]