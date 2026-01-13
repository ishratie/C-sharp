using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Net.Quic;
// unsorted random table min.int[] <= 20, max.int[] <= 

/* 
2 separated algorithms 

1 - bubble sort

2 - merge sort



bonus: 3 algorithms with big massive tables 1000 - 12 000
and count down the time of running algorithm.
quicksort with big n massive tables
*/

public class O5 {
    public static void Main()
    {
        //finding out the difference between time of executioning of alhorithms
        DateTime now = DateTime.Now;
        Console.WriteLine(now.ToString("HH:mm:ss:fff")); // time before executing

        



        Random r = new Random();
        int b = r.Next(0, 21); //creating the random table like the number's which inside of table is a, and how many of these numbers are inside of the table is b
        
        int[] nums = new int[b];

        for (int i = 0; i < b; i++)
        {
            nums[i] = r.Next(0, 101); 
        }

        Console.WriteLine(string.Join(",", nums)); 

        BubbleSort(nums);
        Console.Write("BubbleSort: ");
        Console.WriteLine(string.Join(",", nums));

        //time after bubble executioning
        DateTime now2 = DateTime.Now;
        TimeSpan result2 = now2 - now;
        Console.WriteLine(now2.ToString("HH:mm:ss:fff"));
        Console.WriteLine($"Difference: {result2.TotalMilliseconds} ms");

        Console.Write("MergeSort: ");
        MergeSort(nums, 0, nums.Length - 1);
        Console.WriteLine(string.Join(",",nums));

        //time after merge executioning
        DateTime now3 = DateTime.Now;
        TimeSpan result3 = now3 - now2;
        Console.WriteLine(now3.ToString("HH:mm:ss:fff"));
        Console.WriteLine($"Difference: {result3.TotalMilliseconds} ms");

        Console.Write("QuickSort: ");
        QuickSort(nums, 0, nums.Length - 1); 
        Console.WriteLine(string.Join(",",nums));

        DateTime now4 = DateTime.Now;
        TimeSpan result4 = now4 - now3;
        Console.WriteLine(now4.ToString("HH:mm:ss:fff"));
        Console.WriteLine($"Difference: {result4.TotalMilliseconds} ms");




        // bonus tehtävä


        //1000
        Console.WriteLine("Bonustehtävä.");
        Random ra = new Random();
        int v = ra.Next(1000, 1001); //creating the random table like the number's which inside of table is a, and how many of these numbers are inside of the table is b
        
        int[] numers = new int[v];

        for (int i = 0; i < v; i++)
        {
            numers[i] = ra.Next(0, 101); 
        }
        Console.WriteLine("Unsorted: ");
        Console.WriteLine(string.Join(",", numers)); 

        // algoritm  for 1000

        Console.WriteLine("QuickSort(1000): ");
        QuickSort(numers, 0, numers.Length - 1); 
        Console.WriteLine(string.Join(",",numers));

        //time for execution

        DateTime now5 = DateTime.Now;
        TimeSpan result5 = now5 - now4;
        Console.WriteLine(now5.ToString("HH:mm:ss:fff"));
        Console.WriteLine($"Difference: {result5.TotalMilliseconds} ms");

        // end of algorithm 

        /*!*/ //- is what i need to remember to change

        //2000
        /*!*/Random /*!*/ra1 = new Random();
        /*!*/int v1 = /*!*/ra1.Next(2000, 2001); //creating the random table like the number's which inside of table is a, and how many of these numbers are inside of the table is b
        
        /*!*/int[] /*!*/numers1 = new int[/*!*/v1];

        /*!*/for (int i = 0; i < /*!*/v1; i++)
        {
            numers1[i] = ra.Next(0, 101); 
        }
        Console.WriteLine("Unsorted: ");
        /*!*/Console.WriteLine(string.Join(",", /*!*/numers1)); 

        // algoritm  for 2000

        Console.WriteLine("QuickSort(2000): ");
        /*!*/QuickSort(/*!*/numers1, 0, /*!*/numers1.Length - 1); 
        /*!*/Console.WriteLine(string.Join(",",/*!*/numers1));

        //time for execution

        /*!*/DateTime now6 = DateTime.Now;
        /*!*/TimeSpan result6 = now6 - now5;
        /*!*/Console.WriteLine(now6.ToString("HH:mm:ss:fff"));
        /*!*/Console.WriteLine($"Difference: {result6.TotalMilliseconds} ms");

        // end of algorithm 

        
        //4000
        /*!*/Random /*!*/ra2 = new Random();
        /*!*/int v2 = /*!*/ra2.Next(4000, 4001); //creating the random table like the number's which inside of table is a, and how many of these numbers are inside of the table is b
        
        /*!*/int[] /*!*/numers2 = new int[/*!*/v2];

        /*!*/for (int i = 0; i < /*!*/v2; i++)
        {
            /**/numers2[i] = /**/ra2.Next(0, 101); 
        }
        Console.WriteLine("Unsorted: ");
        /*!*/Console.WriteLine(string.Join(",", /*!*/numers2)); 

        // algoritm  for 4000

        Console.WriteLine("QuickSort(4000): ");
        /*!*/QuickSort(/*!*/numers2, 0, /*!*/numers2.Length - 1); 
        /*!*/Console.WriteLine(string.Join(",",/*!*/numers2));

        //time for execution

        /*!*/DateTime /**/now7 = DateTime.Now;
        /*!*/TimeSpan /**/result7 = /**/now7 - /**/now6;
        /*!*/Console.WriteLine(/**/now7.ToString("HH:mm:ss:fff"));
        /*!*/Console.WriteLine($"Difference: {result7/**/.TotalMilliseconds} ms");

        // end of algorithm 

        //8000
        /*!*/Random /*!*/ra3 = new Random();
        /*!*/int v3 = /*!*/ra3.Next(8000, 8001); //creating the random table like the number's which inside of table is a, and how many of these numbers are inside of the table is b
        
        /*!*/int[] /*!*/numers3 = new int[/*!*/v3];

        /*!*/for (int i = 0; i < /*!*/v3; i++)
        {
            /**/numers3[i] = /**/ra3.Next(0, 101); 
        }
        Console.WriteLine("Unsorted: ");
        /*!*/Console.WriteLine(string.Join(",", /*!*/numers3)); 

        // algoritm  for 8000

        Console.WriteLine("QuickSort(8000): ");
        /*!*/QuickSort(/*!*/numers3, 0, /*!*/numers3.Length - 1); 
        /*!*/Console.WriteLine(string.Join(",",/*!*/numers3));

        //time for execution

        /*!*/DateTime /**/now8 = DateTime.Now;
        /*!*/TimeSpan /**/result8 = /**/now8 - /**/now7;
        /*!*/Console.WriteLine(/**/now8.ToString("HH:mm:ss:fff"));
        /*!*/Console.WriteLine($"Difference: {result8/**/.TotalMilliseconds} ms");

        // end of algorithm 



        Console.WriteLine("Results: ");

        Console.Write("1000:");
        Console.WriteLine($"Difference: {result5/**/.TotalMilliseconds} ms");
        Console.Write("2000:");
        Console.WriteLine($"Difference: {result6/**/.TotalMilliseconds} ms");
        Console.Write("4000:");
        Console.WriteLine($"Difference: {result7/**/.TotalMilliseconds} ms");
        Console.Write("8000:");
        Console.WriteLine($"Difference: {result8/**/.TotalMilliseconds} ms");
        



    }

    class Sort{}
        public static void BubbleSort(int[] nums) // the bubblesorting, the slow but reliable. idea is with every step we cehck the array and swap the big numbers to the right and small numbers to the left until there is nothing to swap.
        {
            for(int i = 0; i < nums.Length - 1; i++)
            {
                bool swap = false;
                for(int j = 0; j < nums.Length - i - 1; j++)
                {
                    if (nums[j] > nums[j+1])
                    { //creating temporary array to swap the numbers
                        int temp = nums[j];
                        nums[j] = nums[j + 1];
                        nums[j + 1] = temp;
                        swap = true;
                    }
                }
            if (!swap) break; // is was no swapping we end the algorithm
            }
            
        }

        public static void MergeSort(int[] nums, int left, int right)
        {
            
            if (left < right) {

                int mid = (left + right) / 2;

                //sort the left half
                MergeSort(nums,left, mid);
                //sort the right half
                MergeSort(nums, mid + 1, right);
                //merge the halves
                Merge(nums, left, mid, right);

            }

        }
        private static void Merge(int[] nums, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;
            int[] L = new int[n1];
            int[] R = new int[n2]; //creating the left and right halves

            for (int i = 0; i < n1; i++)    //assigning left n right halves to numner and split them and "conquer", if the array is too big the algorithm create a lot of halves till the result is 0;
            {
                L[i] = nums[left + i]; // coping the lalves into temporary arrays
            }
            for (int j = 0; j < n2; j++)
            {
                R[j] = nums[mid + 1 + j];
            }

            int iIndex = 0, jIndex = 0;
            while (iIndex < n1 && jIndex < n2) //creating the physical places of indexes for easie manipulating them 
            {
                if (L[iIndex] <= R[jIndex])
                {
                    nums[left] = L[iIndex];
                    iIndex++;
                }
                else
                {  
                    nums[left] = R[jIndex]; // merging them back into nums
                    jIndex++;
                }
                left++;
            }
            while (iIndex < n1) //coping "leftovers of previous executiong, so if they are equal left half n left index -> put number back into ready array and +1 to index
            {
                nums[left] = L[iIndex];
                iIndex++;
                left++;
            } 
            while (iIndex < n2)
            {
                nums[left] = R[jIndex];
                jIndex++;
                left++;
            }


        }

        

        public static void QuickSort(int[] nums, int left, int right) // creating the quick sort, kinda same principle as a merge sort but with indentity
        {
            if (left < right)
            {
                int pivotIndex = Qmerge(nums, left, right); // making pivot, that rook of the array, from pivot depends every manipulation, it can be every index of array but i prefer mid, easier for me to understand
                QuickSort(nums, left, pivotIndex - 1);
                QuickSort(nums, pivotIndex + 1, right);
            }
        }

        private static int Qmerge(int[] nums, int left, int right) // the algorithm, the devide n conquer
        {
            int mid = (left + right) / 2; // creating the middle
            int pivot = nums[mid]; //pivot is the mid element
            int i = left - 1; //the index of left half

            for (int j = left; j < right; j++) // so if j is left aka 0, and less that right aka biggest number of array j is constantly arrise,
            { //so basically this part of code look at every part of array until there is none
                if (nums[j] <= pivot) // until j number hasn't made closer to the "rook of the array" aka pivot  -> we do i++ and swapping 
                {
                    i++;
                    (nums[i], nums[j]) = (nums[j], nums[i]); //swap
                }
            } 
            
            return i; //pivot final position
        }
}