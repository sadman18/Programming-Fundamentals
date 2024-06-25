using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading;

namespace Final_Level_08
{
    internal class Answers
    {
        public void Q1(string input)
        {

        }
        public void Q2(string input)
        {
            string[] store = input.Split(" ");
            int[] counter = new int[10];

            foreach (var s in store)
            {
                if (int.TryParse(s, out int num))
                {
                    counter[num]++;
                }
            }

            List<int> result = new List<int>();

            for (int i = 0; i < counter.Length; i++)
            {
                if (counter[i] % 2 == 0 && counter[i] > 0)
                {
                    result.Add(i);
                }
            }

            Console.WriteLine("Output:");
            Console.WriteLine(string.Join(" ", result));

        }
        //{
        //    string[] store =  input.Split(" ");
        //    char[] counter = new char[10];
        //    foreach (var s in store)
        //    {
        //        int num = int.Parse(s);
        //        counter[num]++;
        //    }
        //    string result = " ";
        //    for (int i = 0; i < counter.Length; i++)
        //    {
        //        if (counter[i]>1 && (counter[i] % 2 == 0))
        //        {

        //             result += counter[i].ToString() + " ";
        //        }

        //    }
        //    Console.WriteLine(result);
        //}



        //public void Q3(string input)
        //{
        //    Dictionary<int, int> keyValuePairs = new Dictionary<int, int>();
        //    int[] keys = new int[input.Length];
        //    int[] values = new int[input.Length];

        //    int min1 = 100;
        //    int max1 = 0;
            
        //    int min2 = 100;
        //    int max2 = 0;
        //    foreach (var pair in input.Split(" "))
        //    {
        //        string[] arr = pair.Split('-');
        //        int key = int.Parse(arr[0]);
        //        int value = int.Parse(arr[1]);

        //        if (max1 < key) max1 = key;if (max2 < value) max2 = value;
        //        if (min1 > key) min1 = key;if (min2 < value) min2 = value;
        //        keyValuePairs.Add(key, value);
               

        //    }

        //    int sum1 = 0;
        //    int sum2 = 0;
        //    for (int i = min1; i <= max1; i++)
        //    {
        //        sum1 += i;
        //        keyValuePairs.[keys] =;
        //    }
        //    for (int i = min1; i <= max1; i++)
        //    {
        //        sum2 += i;
        //    }




        //}


       public void Q4(string input)
        {
            bool x = false;
            int number = int.Parse(input);
            int squared = number * number;

            string[] value = new string[squared.ToString().Length];
            int count = 0;

            foreach (var item in squared.ToString())
            {
                value[count] = item.ToString();
                count++;
            }

            count = 0;
            int length = value.Length;
            int sum1 = 0;
            int sum2 = 0;

            string store1 = "";
            string store2 = "";

            if (length % 2 == 0)
            {
                int len = length / 2 ;

                for (int i = 0; i < len; i++)
                {
                    store1 += value[i];
                   
                }

                for (int j = len; j < length; j++)
                {
                    store2 += value[j];
                    
                }

                sum1 += int.Parse(store1) + int.Parse(store2);
            }
            else
            {
                int len = length / 2;

                for (int i = 0; i <= len; i++)
                {
                    store1 += value[i];

                }

                for (int j = len+1; j < length; j++)
                {
                    store2 += value[j];

                }

                sum1 += int.Parse(store1) + int.Parse(store2);
            }

            Console.WriteLine(store1);
            Console.WriteLine(store2);
            Console.WriteLine(sum1);



        }

        public void Q5(string input)
        {
            string withoutComma = input.Replace(",", "");
            string[] store = new string[2];
            store[0] = withoutComma.Split("0")[0];
            store[1] = withoutComma.Split("0")[1];


            

            int[] count = new int[input.Length];
            int sum = 0;
            for (int i = 0; i < 2; i++)
            {
                foreach (var items in store[i])
                {
                    if (items.C)
                    {

                    }
                }
            }





        }
    }

}