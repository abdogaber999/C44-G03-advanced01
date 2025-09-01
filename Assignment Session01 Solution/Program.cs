using System.Collections;
using System.Runtime.Intrinsics.X86;

namespace Assignment_Session01_Solution
{
    internal class Program
    {
        #region Q5
        static int FirstNonRepeatedChar(string str)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();

            // Step 1: احسب تكرار كل حرف
            foreach (char c in str)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }

            // Step 2: دور على أول حرف مش مكرر
            for (int i = 0; i < str.Length; i++)
            {
                if (freq[str[i]] == 1)
                    return i;
            }

            // لو مفيش حرف مش مكرر
            return -1;
        }
        #endregion
        static void Main(string[] args)
        {

            #region Q1- Create a generic Range<T> class that represents a range of values from a minimum value to a maximum value. The range should support basic operations such as checking if a value is within the range and determining the length of the range.

            //// Example 1: Range of integers
            //Range<int> intRange = new Range<int>(10, 20);
            //Console.WriteLine("Is 15 in range? " + intRange.IsInRange(15));
            //Console.WriteLine("Is 25 in range? " + intRange.IsInRange(25));
            //Console.WriteLine("Length of int range: " + intRange.Length());

            //// Example 2: Range of doubles
            //Range<double> doubleRange = new Range<double>(5.5, 9.9);
            //Console.WriteLine("\nIs 7.2 in range? " + doubleRange.IsInRange(7.2));
            //Console.WriteLine("Length of double range: " + doubleRange.Length());

            #endregion

            #region Q2- You are given an ArrayList containing a sequence of elements. try to reverse the order of elements in the ArrayList in-place(in the same arrayList) without using the built-in Reverse. Implement a function that takes the ArrayList as input and modifies it to have the reversed order of elements.

            //ArrayList arr = new ArrayList() { 1, 2, 3, 4, 5 };

            //Console.WriteLine("Original ArrayList:");
            //foreach (var item in arr)
            //    Console.Write(item + " ");
            //Console.WriteLine();

            //ArrayListHelper.ReverseArrayList(arr);

            //Console.WriteLine("Reversed ArrayList:");
            //foreach (var item in arr)
            //    Console.Write(item + " ");
            //Console.WriteLine();

            #endregion

            #region Q3- You are given a list of integers. Your task is to find and return a new list containing only the even numbers from the given list.

            //List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6 };

            //List<int> evenNums = ListHelper.GetEvenNumbers(nums);

            //Console.WriteLine("Even numbers:");
            //foreach (int n in evenNums)
            //{
            //    Console.Write(n + " ");
            //}

            #endregion

            #region Q4- implement a custom list called FixedSizeList<T> with a predetermined capacity. This list should not allow more elements than its capacity and should provide clear messages if one tries to exceed it or access invalid indices.

            //FixedSizeList<int> myList = new FixedSizeList<int>(3);

            //myList.Add(10);
            //myList.Add(20);
            //myList.Add(30);

            //Console.WriteLine("Element at index 1: " + myList.Get(1));

            //try
            //{
            //    myList.Add(40); // هنا هيعمل Exception عشان الليست مليانة
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Error: " + ex.Message);
            //}

            //try
            //{
            //    Console.WriteLine(myList.Get(5)); // هنا هيعمل Exception عشان index غلط
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Error: " + ex.Message);
            //}


            #endregion

            #region Q5- Given a string, find the first non-repeated character in it and return its index. If there is no such character, return Hint: you can use dictionary

            string input = "swisss";
            int index = FirstNonRepeatedChar(input);

            if (index != -1)
                Console.WriteLine($"First non-repeated character: '{input[index]}' at index {index}");
            else
                Console.WriteLine("No non-repeated character found.");
        

        #endregion

    }
    }
}
