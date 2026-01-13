using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Xml;

/// @author discipline
/// @version 20.11.2025
/// <summary>
/// self made queue commands + selfmade queue
/// </summary>
public class O2
{

    class SpecialQueue // creating the selfmade class of queue
    {
        

        private Node first; //making the node substance of first
        private Node last; // making the node substance of last
        private Node value; // making the node substance of the content the selected item 
        private int count = 0;
        
        
        
        public void enqueue(int x) //creating the functuon
        {
            Node newNode = new Node(x);
            
            if (first == null) // if first is nothing please make first into the last in the node mode
            {
                first = last = newNode;
            }
            else // if first condition is false please make last.next number
            {
                last.next = newNode;
                last = newNode;
            }

            count++; //add 1 to the count
        }

        public int dequeue() //creating the functuon
        {
            if (first == null) // if first substance is nothing pls return the cmd line of empty queue
            {
                Console.WriteLine("jono on tyhjä");
                return -1;
            }

            int value = first.value; // make int value -> first.value
                first = first.next; // and first is the next first of the queue
                
                if (first == null) // if first is nothing make last nothing 
                    last = null;
                

               
            
            count--; // decrease the count of queue items by 1
            return value;
        }

        public bool onkoTyhja() // making the function
        {
            return first == null; // return the empty first substance of queue
        }

        public int koko() // making the function of finding out the size of queue
        {
            return count; // pls return the size
        }

        public int front() //making function
        {
            if (first == null) //if first is nothing return the first and print cmd.
            {
                Console.WriteLine("jono on tyhjä");

                return -1;
            }

            return first.value;
        }
        
    }

    class Node // node opperation values
    {
        public int value;
        public Node next;

        public Node(int value)
        {
            this.value = value;
            this.next = null;
        }
    }
    

    
    
    

    public static void Main() //making the commdans work
    {
        SpecialQueue raw = new SpecialQueue();
        
        raw.enqueue(10);
        raw.enqueue(50);
        raw.enqueue(75);
        
        Console.WriteLine(raw.koko());
        Console.WriteLine(raw.front());
        Console.WriteLine(raw.dequeue());
        Console.WriteLine(raw.onkoTyhja());
        

    }
}