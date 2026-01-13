using System;
using System.Globalization;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Security.AccessControl;

public class BinarySearch
{
    /*public Node root;


    class Node
    {
        public int key;
        public Node left, right;

        public Node(int key)
        {
            this.key = key;
            left = right = null;
        }
    }^*/

    public int BSearcher(int[] array ,int target, out int steps )
    {
        int left = 0; int right = array.Length - 1;
        steps = 0;
        // Node current = root;

        while (left <= right)
        {
            steps++;
            int mid = (left + right) / 2;

            if (array[mid] == target)
            {
                return mid;
            }
            else if (array[mid] < target)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
            
        }

        return -1;
    }






    class randomNumbers
    {
        private Random r = new Random();
        
        public int[] numbersArray;

        public randomNumbers()
        {
            int smallSize = r.Next(1, 101); // numbers in the array
            numbersArray = new int[smallSize];
            // int bigSize = r.Next(0, 101);

            for (int i = 0; i < numbersArray.Length; i++)
            {
                numbersArray[i] = r.Next(1, 101);
            }

            Console.WriteLine("Array size: " + smallSize);

            Console.WriteLine("Numbers " + string.Join(", ", numbersArray));
            
        }
    }

    class Sorter
    {
        public int[] Sort(int[] array)
        {
            Array.Sort(array);
            return array;
        }
    }




    public static void Main(string[] args)
    {
        randomNumbers rrr = new randomNumbers();
        Sorter sss = new Sorter();

        int[] sorted = sss.Sort(rrr.numbersArray);

        Console.WriteLine("Sorted: " + string.Join(", ", sorted));
        
        Console.WriteLine("Search for: ");
        
        int target = int.Parse(Console.ReadLine());
        
        BinarySearch bs = new BinarySearch();
        int steps;
        int index = bs.BSearcher(sorted, target, out steps);

        Console.WriteLine("How many steps: " + steps);
        


        if (index != -1)
        {
            Console.WriteLine($"Found {target} at index {index} in {steps} steps.");
        }
        else
        {
            Console.WriteLine($"{target} not found after {steps} steps.");
        }







    }
}