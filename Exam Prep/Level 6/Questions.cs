//06 Positive and Negative
//Read in a string of numbers split by a space. Split the original array into 2 arrays.
//1 that contains the positive numbers including 0 and the other containing the negative numbers.

//Note: use of Linq-library or Array-library is forbidden!

//Input/Output
//input:
//3 - 5 0 2 28 - 1 - 17 288 - 99 - 4
//output:
//3 0 2 28 288
//- 5 - 1 - 17 - 99 - 4

//input:
//9 1 8 2 - 3 7 4 6 - 5
//output:
//9 1 8 2 7 4 6
//- 3 - 5

//#########################################################################
//Question 1:

//Write a C# program that takes a string of words separated by space and splits them into two arrays.
//One array should contain words with an odd number of letters,
//and the other should contain words with an even number of letters.

//Input:
//programming is fun and challenging

//Output:
//programming challenging

//is fun and

//#########################################################################
//06 Element frequency

//Read in an array of characters. (Your're allowed to use .ToCharArray()) 
//Count for each character in the array the frequency of it's occurence.
//Tip: Use the ascii values and create an array of integers that houses every single possible character.
//Note: use of Linq-library or Array-library is forbidden!

//input:
//hello, world!

//output:
//Character ' ': 1 times
//Character '!': 1 times
//Character ',': 1 times
//Character 'd': 1 times
//Character 'e': 1 times
//Character 'h': 1 times
//Character 'l': 3 times
//Character 'o': 2 times
//Character 'r': 1 times
//Character 'w': 1 times

//input:
//acdc
//output:
//Character 'a': 1 times
//Character 'c': 2 times
//Character 'd': 1 times

//#########################################################################
//06 Rotate

//Read in an array of integers and rotate it a specified number (never greater than array length!)
//of places to the left.

//Note: use of Linq - library or Array-library is forbidden!
//Hint: write it down, and calculate new indices of every element!

//Input/Output
//input:
//27 8 3 9 12 41 36 15
//3
//output:
//9 12 41 36 15 27 8 3

//input:
//9 8 7 6 5 4 3 2 1
//5
//output:
//4 3 2 1 9 8 7 6 5

//#########################################################################

//06 Reverse

//Read a string and transform it to an array. Take each word from that array and reverse the words.
//Print out the new array.
//Note: use of Linq-library or Array-library is forbidden!

//Input/Output
//input:
//Once I make my move, the Queen will take me. Then you're free to check the king.
//output:
//ecnO I ekam ym , evom eht neeuQ lliw ekat .em nehT er'uoy eerf ot kcehc eht .gnik

//input:
//No.Ron, NO! What is it ? He's going to sacrifice himself. No, you can't, there must be another way!
//output:
//.oN , noR !ON tahW si ?ti s'eH gniog ot ecifircas .flesmih ,oN uoy ,t'nac ereht tsum eb rehtona !yaw

//#########################################################################

//06 Swap

//Read in an intiger, indicating a square array. Next, read in every element of this 2D-array string by string, split with a space.
//Lastly, swap around the rows and columns and print out your new array.

//Note: use of Linq-library or Array-library is forbidden!

 

//Input/Output
//input:
//4
//9 7 5 3
//1 2 3 4
//5 6 7 8
//1 9 1 9
//output:
//9 1 5 1
//7 2 6 9
//5 3 7 1
//3 4 8 9

//input:
//2
//28 17
//35 99
//output:
//28 35
//17 99