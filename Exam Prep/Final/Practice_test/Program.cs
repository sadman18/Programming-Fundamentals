using System;
namespace Practice_test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("How many times!");
            //int times = int.Parse(Console.ReadLine());
            //double sum = 0;
            //double avg = 0;
            //for (int i = 0; i < times; i++)
            //{
            //     string input = Console.ReadLine();
            //    if (double.TryParse(input,out double number))
            //    {
            //        sum += number;
            //    }
            //    avg = sum / times;
            //}
            //Console.WriteLine($"average : {avg:F2}");
            //Console.WriteLine($"average as integer : {(int)avg}");

            //double bmi;
            //double weight = double.Parse(Console.ReadLine());
            //double height = double.Parse(Console.ReadLine());
            //bmi = weight / (Math.Pow(height,2));

            //Console.WriteLine($"{bmi:f2}");
            //    Console.WriteLine("Enter three characters:");

            //    // Input
            //    char[] characters = new char[4];
            //    for (int i = 0; i < 4; i++)
            //    {
            //        characters[i] = Console.ReadKey().KeyChar;
            //        Console.WriteLine();
            //    }

            //    // Reverse characters using a loop
            //    ReverseCharacters(characters);

            //    // Output
            //    Console.WriteLine("Output:");
            //    Console.WriteLine(new string(characters));
            //}

            //static void ReverseCharacters(char[] array)
            //{
            //    int start = 0;
            //    int end = array.Length - 1;

            //    while (start < end)
            //    {
            //        // Swap characters
            //        char temp = array[start];
            //        array[start] = array[end];
            //        array[end] = temp;

            //        // Move indices
            //        start++;
            //        end--;
            //    }
            //}


            //string input = Console.ReadLine();

            //if (decimal.TryParse(input, out decimal number))
            //{
            //    decimal decimalPart = number % 1;
            //    decimal IntegerPart = number / 1;


            //    decimal roundedDecimalPart = Math.Round(decimalPart, 6);
            //    decimal integer = number - decimalPart;
            //    Console.WriteLine($"Decimal part = {roundedDecimalPart:F6} ");
            //    Console.WriteLine($"Decimal part : Integer Part = {decimalPart:F6}:{(int)integer} ");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input. Please enter a valid decimal number.");
            //}

            //try
            //{
            //    string input = Console.ReadLine();

            //    if (int.TryParse(input, out int num))
            //    {
            //        switch (num)
            //        {
            //            case 1:
            //                Console.WriteLine("January");
            //                break;
            //            case 2:
            //                Console.WriteLine("February");
            //                break;
            //            case 3:
            //                Console.WriteLine("March");
            //                break;
            //            case 4:
            //                Console.WriteLine("April");
            //                break;
            //            case 5:
            //                Console.WriteLine("May");
            //                break;
            //            case 6:
            //                Console.WriteLine("June");
            //                break;
            //            case 7:
            //                Console.WriteLine("July");
            //                break;
            //            case 8:
            //                Console.WriteLine("August");
            //                break;
            //            case 9:
            //                Console.WriteLine("September");
            //                break;
            //            case 10:
            //                Console.WriteLine("October");
            //                break;
            //            case 11:
            //                Console.WriteLine("November");
            //                break;
            //            case 12:
            //                Console.WriteLine("December");
            //                break;
            //            default:
            //                throw new ArgumentOutOfRangeException();
            //        }
            //    }
            //    else
            //    {
            //        throw new FormatException();
            //    }
            //}
            //catch (FormatException)
            //{
            //    Console.WriteLine("Invalid input. Please enter a valid number.");
            //}
            //catch (ArgumentOutOfRangeException)
            //{
            //    Console.WriteLine("Invalid month number. Please enter a number between 1 and 12.");
            //}
            //catch (Exception)
            //{
            //    Console.WriteLine("An unexpected error occurred.");
            //}

            //int length =int.Parse(Console.ReadLine());
            //string[] sides = new string[length];

            //for (int i = 0; i < length; i++)
            //{
            //    sides[i] = Console.ReadLine();

            //}
            //if (sides[0] == sides[1] && sides[1] == sides[2])
            //{
            //    Console.WriteLine("equilateral");
            //}
            //else if (sides[0] == sides[1] || sides[1] == sides[2] || sides[0] == sides[2])
            //{
            //    Console.WriteLine("isosceles");
            //}
            //else
            //{
            //    Console.WriteLine("scalene");
            //}


            //###########
            //char input = Console.ReadKey().KeyChar;
            //Console.WriteLine();
            //string vowel = "aeiou";

            //if (char.IsDigit(input))
            //{
            //    Console.WriteLine("it's a digit");
            //}
            //if (char.IsLetter(input))
            //{
            //    if (vowel.Contains(input))
            //    {
            //        Console.WriteLine("it's a vowel");
            //    }
            //    else
            //    {
            //        Console.WriteLine("it's a consonent");

            //    }
            //}
            //if (char.IsSeparator(input) || char.IsPunctuation(input))
            //{
            //    Console.WriteLine($"it's a Special one : {input}");
            //}

            //###########

            //Console.WriteLine("Enter your correct PIN: ");
            //string correctPIN = Console.ReadLine();



            //Console.WriteLine("Enter your PIN to withdraw: ");
            //string guess = Console.ReadLine();

            //int maxcount = 3;
            //int count = 1;
            //while (count <= maxcount)
            //{


            //    if (guess == correctPIN && count < 3)
            //    {
            //        Console.WriteLine("Succesful withdrawal");

            //        guess = Console.ReadLine();
            //        count++;


            //    }

            //    else if (count == 3)
            //    {
            //        Console.WriteLine("Too many attemps");
            //        break;
            //    }

            //    else
            //    {
            //        Console.WriteLine("Enter your PIN again: ");
            //        break;

            //    }

            //}

            //###########


            //int input = int.Parse(Console.ReadLine());
            //int first = 0;
            //int second = 1;
            //int temp = 0;
            //for (int i = 0; i < input - 1; i++)
            //{
            //    temp = first + second;
            //    first = second;
            //    second = temp;

            //}
            //Console.WriteLine($"Previous: {first} and current: {temp}");


            //###########
            //double input = double.Parse(Console.ReadLine());
            //double sum = 0;
            //for (double i = 1; i <= input; i++)
            //{
            //    sum += (1 / i);
            //    Console.Write($"1/{i}");
            //    if (i < input) // Add this condition to prevent the last "+" and space
            //    {
            //        Console.Write(" + ");
            //    }
            //}
            //Console.WriteLine();
            //Console.WriteLine($"sum = {sum:F5}");


            //###########

            //{
            //    string input1 = Console.ReadLine();
            //    string input2 = Console.ReadLine();
            //    string mix = "";

            //    int maxLength = Math.Max(input1.Length, input2.Length);

            //    for (int i = 0; i < maxLength; i++)
            //    {
            //        if (i < input1.Length)
            //        {
            //            mix += input1.ElementAt(i);
            //        }

            //        if (i < input2.Length)
            //        {
            //            mix += input2.ElementAt(i);
            //        }
            //    }

            //    Console.WriteLine(mix);

            //}

            //string input1 = Console.ReadLine();

            //string input2 = Console.ReadLine();

            //string mix = "";

            //int maxLength = Math.Max(input1.Length, input2.Length);

            //for (int i = 0; i < maxLength; i++)
            //{
            //    if (input1.Length > input2.Length)
            //    {
            //        if (i < input1.Length)
            //        {
            //            mix += input1[i];
            //        }
            //        if (i < input2.Length)
            //        {
            //            mix += input2[i];
            //        }

            //    }
            //    else
            //    {
            //        if (i < input2.Length)
            //        {
            //            mix += input2[i];
            //        }

            //        if (i < input1.Length)
            //        {
            //            mix += input1[i];
            //        }

            //    }


            //}

            //Console.WriteLine(mix);


            //int input = int.Parse(Console.ReadLine());

            //for (int i = 0; i <= input; i++)
            //{
            //    for (int j = 0; j < i; j++)
            //    {
            //        Console.Write("0");
            //    }

            //}

            // try 2
            //for (int i = 0; i <= input; i++)
            //{
            //    for (int j = 0; j <= i; j++)
            //    {
            //        Console.Write("0");

            //    }
            //    for (int k = input-1; k > i; k--)
            //    {
            //        Console.Write("~");
            //    }
            //    Console.WriteLine();

            //}

            //try 3

            //for (int i = 0; i < input; i++)
            //{
            //    for (int l = 0; l <= i; l++)
            //    {
            //        Console.Write("0");
            //        Console.Write(" ");

            //    }
            //    for (int j = input - 1; j > i; j--)
            //    {
            //        Console.Write("~");
            //        Console.Write(" ");
            //        Console.Write("~");
            //        Console.Write(" ");


            //    }
            //    for (int k = 0; k <= i; k++)
            //    {
            //        Console.Write("0");
            //        Console.Write(" ");

            //    }
            //    Console.WriteLine();

            //}

            //int sum = 0;
            //for (int i = 0; i <= 7; i++)
            //{
            //    for (int j = 0 ; j < i; j++)
            //    {
            //        sum++;
            //        Console.Write(sum + " ");
            //    }
            //    Console.WriteLine();
            //}

            //int first = int.Parse(Console.ReadLine());
            //int second = int.Parse(Console.ReadLine());

            //int min = Math.Min(first, second);
            //int max = Math.Max(first, second);
            //double mult = 1;
            //for (int i = min; i <= max; i++)
            //{
            //    if (i%2==0)
            //    {
            //        Console.WriteLine(i);
            //        mult *= i;
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine(mult);

            //Console.WriteLine("stop X");
            //int large = int.MinValue;

            //while (true)
            //{
            //    string input = Console.ReadLine().ToUpper();

            //    if (input != "X" && int.TryParse(input, out int number))
            //    {
            //        if (large<number)
            //        {
            //            large = number;
            //        }


            //    }
            //    else
            //    {
            //        break;
            //    }

            //}
            //Console.WriteLine(large);

            //################  05

            //Console.WriteLine("05 IsoGram");
            //string input = Console.ReadLine();
            //bool flag = false;
            //string store = string.Empty;
            //for (int i = 0; i < input.Length; i++)
            //{
            //    if (!store.Contains(input[i]))
            //    {
            //        store+= input[i];
            //    }
            //}
            //if (store.Length == input.Length)
            //{
            //    flag = true;
            //    Console.WriteLine(flag);
            //}
            //else
            //{
            //    Console.WriteLine(flag);
            //}


            //################

            //string input = Console.ReadLine();
            //string fileName = input.Replace(" ", "");
            //StreamReader sr = File.OpenText($"{fileName}.txt");
            //string file = sr.ReadToEnd();
            //sr.Close();

            //string lower = input.ToLower();
            //Regex mypattern = new Regex(lower);
            //MatchCollection matches = mypattern.Matches(file);

            //int count = 0;
            //foreach (var item in matches)
            //{
            //    count++;
            //    Console.WriteLine($"{item} : {count}");
            //}


            //################

            //Console.Write("Enter a sentence: ");
            //string input = Console.ReadLine();

            //string punctuation = ".,?!:()-{}[];'";
            //string[] words = input.Split(' ');

            //int count = 0;
            //string[] sentence = new string[words.Length];

            //foreach (string item in words)
            //{
            //    string store = "";

            //    foreach (char c in item)
            //    {
            //        if (!punctuation.Contains(c.ToString()))
            //        {
            //            store += c;
            //        }
            //    }

            //    if (store != "")
            //    {
            //        sentence[count] = store;
            //        count++;
            //    }
            //}

            //string correctedSentence = string.Join(" ", sentence, 0, count);
            //Console.WriteLine(correctedSentence);

            //string input = Console.ReadLine();
            //string store = "";
            //string punctuation = ".,?!:-(){}[];'\"";

            //for (int i = 1; i < input.Length; i++)
            //{
            //    // Check the current character against the previous one
            //    if (punctuation.Contains(input[i]))
            //    {
            //        if (input[i] != input[i - 1])
            //        {
            //            store += input[i];
            //        }
            //    }
            //    else
            //    {
            //        store += input[i];
            //    }
            //}

            //// Include the first character
            //store = input[0] + store;

            //Console.WriteLine(store);


            //################
            //string word = Console.ReadLine();    // "dance"   //jump  
            //string nest = Console.ReadLine();   // "ddandancddadancenceanceeceance";  
            //int count = 0;

            //for (int i = 0; i < (nest.Length / word.Length) - 1; i++)
            //{
            //    nest.Replace(word, "");
            //    count++;
            //}

            //Console.WriteLine(count);

            //################

            //string input = "queen.txt";

            //string file = Console.ReadLine(); //queen.txt coppens.txt

            //StreamReader read = File.OpenText(input);
            //string text = read.ReadToEnd();
            //read.Close();

            //int len = text.Length;

            //string[] store = new string[2];

            ////for (int i = 0; i < 2; i++)
            ////{
            ////    for (int j = i; j < text.Length; j += 2)
            ////    {
            ////        store[i] += text[j];
            ////    }
            ////    Console.WriteLine(store[i]);

            ////}

            //for (int i = 0; i < 2; i++)
            //{
            //    for (int j = i; j < len; j+=2)
            //    {
            //        store[i] += text[j];
            //    }
            //    Console.WriteLine(store[i]);
            //}


            //################

            //string file1 = "Oak.txt";//Console.ReadLine();  
            //string file2 = "Jake.txt"; //Console.ReadLine();
            //int line = 23;
            //string[] text = new string[2];
            //string[] AllTexts = new string[2];
            //string store = string.Empty;

            //// Read text files
            //for (int i = 0; i < 2; i++)
            //{
            //    Console.Write($"Enter the path for file {i + 1}: ");
            //    text[i] = Console.ReadLine();

            //    if (File.Exists(text[i]))
            //    {
            //        AllTexts[i] = File.ReadAllText(text[i]);
            //    }
            //    else
            //    {
            //        Console.WriteLine($"File {text[i]} not found.");
            //        return;
            //    }
            //}


            //// Get the specified length
            //Console.Write("Enter the specified length: ");
            //int length = int.Parse(Console.ReadLine());

            //// Concatenate characters alternately up to the specified length
            //for (int i = 0; i < length; i++)
            //{
            //    if (i < AllTexts[0].Length)
            //    {
            //        store += AllTexts[0][i];
            //    }

            //    if (i < AllTexts[1].Length)
            //    {
            //        store += AllTexts[1][i];
            //    }
            //}

            //Console.WriteLine(store);


            //################

            //string input = Console.ReadLine(); //Lucy.txt  Anthony  ,  Sophia.txt 12
            //StreamReader streamReader = File.OpenText(input);
            //string read = streamReader.ReadToEnd();
            //streamReader.Close();

            //string[] store = input.Split(".");
            //string name = Console.ReadLine();

            //if (!int.TryParse(name, out int number))
            //{
            //    Regex rx = new Regex($"{store[0]}", RegexOptions.IgnoreCase);
            //    Console.WriteLine(rx.Replace(read, name));

            //    rx.Replace(read, name);

            //}
            //else
            //{
            //    Console.WriteLine($"{number} is not a name.");
            //}

            ////################

            //string input = "Six sick hicks nick six slick bricks with picks and sticks"; 
            ////"MmmmmmMeeeeEcccchhhhhhHHHHHhhhheeeeeelllllllLeeeeNNNn";

            //string store = "";

            //for (int i = 0; i < input.Length; i++)
            //{
            //    if (!store.Contains(input[i]))
            //    {
            //        store += input[i];
            //    }
            //}
            //Console.WriteLine(store);


            ////################
            ///
            //string input = "That's one small step for a man, a giant leap for mankind.";
            //string input = "A Belgian phone number always starts with the area code: +32!";
            //string newInput = input.Replace(" ", "");
            //string vowels = "AEIOUaeiou";
            //int con = 0;
            //int vow = 0;
            //int dig = 0;
            //int spec = 0;

            //foreach(char c in newInput)
            //{
            //    if (char.IsLetterOrDigit(c))
            //    {
            //        if (char.IsDigit(c))
            //        {
            //            dig++;
            //        }
            //        else if (vowels.Contains(c))
            //        {
            //            vow++;
            //        }
            //        else
            //        {
            //            con++;
            //        }
            //    }
            //    else
            //    {
            //        spec ++;
            //    }
            //}
            //Console.WriteLine($"consonants: {con}\r\nvowels: {vow}\r\ndigits: {dig}\r\nother: {spec}");

            //################
            //string input = "Once I make my move, the Queen will take me.Then you're free to check the king.";


            //string store = "";

            //foreach (var item in input.Split(" "))
            //{
            //    for (int i = item.Length - 1; i >= 0; i--)
            //    {

            //        store += item[i];
            //    }
            //    store += " ";


            //}
            //Console.WriteLine(store);

            //string input = "3 -5 0 2 28 -1 -17 288 -99 -4";
            //string input = "9 1 8 2 -3 7 4 6 -5";
            //string[] store = input.Split(" ");
            //string Pos = "";
            //string Neg = "";

            //for (int i = 0; i < store.Length; i++)
            //{

            //    if (int.TryParse(store[i],out int number))
            //    {
            //        if (number>=0)
            //        {
            //            Pos += number + " ";
            //        }
            //        else
            //        {
            //            Neg += number + " ";
            //        }

            //    }

            //}
            //Console.WriteLine(Pos);
            //Console.WriteLine(Neg);

            //string input = "hello world!";

            //char[] store = input.ToCharArray();
            //int[] C = new int[256];

            //foreach (char item in input)
            //{
            //    C[item]++;

            //}

            //for (int i = 0; i < C.Length; i++)
            //{
            //    if (C[i] > 0)
            //    {
            //        Console.WriteLine($"Character '{(char)i}': {C[i]} times");
            //    }
            //}

            //int[] Cstore = new int[256];

            //foreach (var item in input)
            //{
            //    Cstore[item]++;
            //}
            //for (int i = 0; i < Cstore.Length; i++)
            //{
            //    if (Cstore[i]>0)
            //    {
            //        Console.WriteLine($"Character {(char)i}:{Cstore[i]}");
            //    }
            //}

            //string input = "27 8 3 9 12 41 36 15";
            //string input = "9 8 7 6 5 4 3 2 1";
            //int rotate = int.Parse(Console.ReadLine());
            //string[] numbers = input.Split(" ");
            //int length = input.Length;
            //string store = "";


            //    for (int i = rotate; i < numbers.Length; i++)
            //    {
            //        store += numbers[i]+ " ";
            //    }

            //for (int i = 0; i < rotate; i++)
            //{
            //    store += numbers[i] + " ";
            //}

            //Console.WriteLine(store);


            //####################

            //int num = int.Parse(Console.ReadLine());
            //string[,] matrix = new string[num,num];

            //for (int i = 0; i < num; i++)
            //{
            //    string[] row = Console.ReadLine().Split(" ");
            //    for (int j = 0; j < num; j++)
            //    {
            //        matrix[i, j] += int.Parse(row[j]);
            //    }

            //}

            //for (int i = 0; i < num; i++)
            //{
            //    string[] row = Console.ReadLine().Split(" ");
            //    for (int j = 0; j < num; j++)
            //    {
            //        matrix[i,j] += row[j];
            //    }
            //}
            //for (int i = 0; i < num; i++)
            //{
            //    for (int j = 0; j < num; j++)
            //    {
            //        Console.Write(matrix[j, i] + " ");
            //    }
            //    Console.WriteLine();
            //}

            //string input = "15 13 18 19 26 35 22 33 21 27";
            //string[] store = input.Split(" ");
            //int[] numbers = new int[store.Length];
            //for (int i = 0; i < store.Length; i++)
            //{
            //    int count = -1;
            //    if (int.TryParse(store[i], out int number))
            //    {
            //        numbers[i] = number;

            //    }
            //}



            //Array.Sort(numbers);

            //int temp = 0;
            //for (int i = 0; i < length; i++)
            //{
            //    if (temp > numbers)
            //    {

            //    }
            //}


            //string[] input = Console.ReadLine().Split(" ");      //15 13 18 19 26 35 22 33 21 27     33  //3 1 2 7 4 8 4 3 5 2 7 9 6 1       8
            //int[] numbers = new int[input.Length];
            //int secondHigh = 0;
            //int max = 0;
            //for (int i = 0; i < input.Length; i++)
            //{
            //    if (int.TryParse(input[i], out int number))
            //    {
            //        numbers[i] = number;
            //    }
            //    // sorting left

            //    if (max < number)
            //    {
            //        secondHigh = max;
            //        max = number;
            //    }
            //    else if (secondHigh < number && secondHigh < max)
            //    {
            //        secondHigh = number;
            //    }


            //}
            //Console.WriteLine(secondHigh);




            //string[] input = Console.ReadLine().Split(' ');
            //int[] numbers = new int[input.Length];
            //for (int i = 0; i < input.Length; i++)
            //{
            //    numbers[i] = int.Parse(input[i]);
            //}
            //int value = int.Parse(Console.ReadLine());
            //int[] newNumbers = new int[numbers.Length + 1];

            //int newIndex = 0;
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] < value)
            //    {
            //        newNumbers[newIndex] = numbers[i];
            //        newIndex++;
            //    }
            //    else
            //    {
            //        break;
            //    }
            //}

            //newNumbers[newIndex] = value;
            //newIndex++;

            //for (int i = newIndex; i < newNumbers.Length; i++)
            //{
            //    newNumbers[i] = numbers[i - 1];
            //}

            //foreach (int element in newNumbers)
            //{
            //    Console.Write(element + " ");
            //}


            //string inputArray = Console.ReadLine();//reading an array
            //string aValue = Console.ReadLine();//reading a value

            //string allValue = inputArray + " " + aValue;//adding all the values

            //string[] newArray = allValue.Split(" "); //making an array

            //int[] array = Array.ConvertAll(newArray, int.Parse);//converting to int

            //int temp = 0;

            //for (int i = 0; i < array.Length; i++)
            //{
            //    for (int j = i + 1; j < array.Length; j++)
            //    {
            //        if (array[i] > array[j])
            //        {
            //            temp = array[i];
            //            array[i] = array[j];
            //            array[j] = temp;
            //        }
            //    }
            //}
            //foreach (int item in array)
            //{
            //    Console.Write($"{item} ");
            //}

            //string[] input = "dream stream".Split(" ");
            //string w1 = "";
            //string w2 = "";
            //string store = "";

            //int length = Math.Max(input[0].Length, input[1].Length);

            //// Reverse each word in the input array
            //for (int i = 0; i < 2; i++)
            //{
            //    string rev = "";
            //    for (int j = 0; j < input[i].Length; j++)
            //    {
            //        rev += input[i][input[i].Length - j - 1];
            //    }
            //    string[] w = new string[rev.Length];
            //    w[i] = rev;

            //    if (i == 0)
            //    {
            //        w1 = w[0];
            //    }
            //    else
            //    {
            //        w2 = w[1];
            //    }
            //}

            //// Find the common suffix
            //for (int i = length - 1; i >= 0; i--)
            //{
            //    if (w1[i] == w2[i])
            //    {
            //        store = w1[i] + store;
            //    }
            //    else
            //    {
            //        break;
            //    }
            //}

            //Console.WriteLine(store);

            ////##################  final questions 

            //string fileName = "Oak.txt";
            //int lineNumber = 3;

            //string[] lines = File.ReadAllLines(fileName);

            //if (lineNumber <= lines.Length)
            //{
            //    string sentence = lines[lineNumber - 1];
            //    bool isPangram = IsPangram(sentence);

            //    // Output the result
            //    Console.WriteLine($"The sentence at line {lineNumber} is{(isPangram ? "" : " not")} a pangram");
            //}
            //else
            //{
            //    Console.WriteLine($"Line {lineNumber} is not present in the file.");
            //}

            //static bool IsPangram(string sentence)
            //{
            //    // Create an array to track the presence of each lowercase letter
            //    bool[] letterPresent = new bool[26];

            //    // Iterate through each character in the sentence
            //    foreach (char c in sentence.ToLower())
            //    {
            //        if (char.IsLetter(c))
            //        {
            //            // Set the corresponding index to true if the character is a letter
            //            letterPresent[c - 'a'] = true;
            //        }
            //    }

            //    // Check if all letters are present
            //    for (int i = 0; i < letterPresent.Length; i++)
            //    {
            //        if (!letterPresent[i])
            //        {
            //            return false; // If any letter is missing, it's not a pangram
            //        }
            //    }

            //    return true; // All letters are present, it's a pangram
            //}

            ////##################  final questions 

            //{
            //    Console.Write("Input: ");
            //    int number = int.Parse(Console.ReadLine());

            //    if (IsKaprekar(number))
            //    {
            //        Console.WriteLine($"{number} is a Kaprekar number");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"{number} is not a Kaprekar number");
            //    }
            //}

            //static bool IsKaprekar(int num)
            //{
            //    long square = (long)num * num;
            //    string squareStr = square.ToString();

            //    for (int i = 1; i < squareStr.Length; i++)
            //    {
            //        int leftPart = int.Parse(squareStr.Substring(0, i));
            //        int rightPart = int.Parse(squareStr.Substring(i));

            //        if (leftPart + rightPart == num && leftPart != 0 && rightPart != 0)
            //        {
            //            return true;

            //        }
            //    }


            //    return false;
            //}


            ////##################  final questions 

            //Input
            //1,1,0,1,0,0,1,1,1

            //Output
            //[2, 1, 3]


            //string input = "1,1,1,1,0,0,1,0,0,1,1,1";
            //input = input.Replace(",", "");

            //int count = 0;
            //List<int> occurrences = new List<int>();


            //for (int i = 0; i < input.Length; i++)
            //{
            //    if (input[i] == '1')
            //    {
            //        count++;
            //    }
            //    else if (input[i] == '0' && count > 0)
            //    {
            //        occurrences.Add(count);
            //        count = 0;
            //    }
            //}

            //if (count > 0)
            //{
            //    occurrences.Add(count);
            //}

            //// Convert List<int> to array if needed
            //int[] occurrencesArray = occurrences.ToArray();

            //// Print the result
            ////Console.WriteLine($"Output: [{string.Join(",", occurrencesArray)}]");
            //Console.WriteLine(string.Join(",", occurrencesArray));


            string input = "1 2 3 4 5 6";
            int[] numbers = Array.ConvertAll(input.Split(" "), int.Parse);

            Console.WriteLine(string.Join("-",numbers));




        }

    }

}


