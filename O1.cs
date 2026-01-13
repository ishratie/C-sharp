using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;

/// @author discipline
/// @version 13.11.2025
/// <summary>
/// 
/// </summary>
public class O1
{
    /// <summary>
    /// 
    /// </summary>
    public static void Main()
    {
        Random r = new Random();
        int a = r.Next(0, 101);
        int b = r.Next(0, 101);

        int result = Algorithm1(new int[] { a, b });
        Console.WriteLine(result);
        int[] nums = {a, b};
        Algorithm1(new int[]{a, b});
        
    }

    public static int Algorithm1(int[] nums)
    {
        int arvo = 0;
        int summa = 0;
        if (nums[0] - nums[1] < arvo)
        {
            summa += nums[1] - nums[0];
            
        }   
        else if (nums[0] - nums[1] > arvo)
        { 
            summa += nums[0] - nums[1];
            
        }

        return summa;
    }
}