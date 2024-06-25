//06 Reverse

//Read a string and transform it to an array. Take each word from that array and reverse the words. Print out the new array.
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

using System;

namespace _06_Reverse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            string store = "";

            foreach (var item in input.Split(" "))
            {
                for (int i = item.Length-1; i >= 0 ; i--)
                {

                    store += item[i];
                }
                store += " ";


            }
            Console.WriteLine(store);

        }
    }
}
