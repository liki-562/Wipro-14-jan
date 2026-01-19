using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections__stack_and_queue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> stack = new Stack<int>();   
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);
            int poppedValue = stack.Pop(); // poppedValue should be 3   
            Console.WriteLine("Popped Value: " + poppedValue);
            int topValue = stack.Peek(); // topValue should be 2
            Console.WriteLine("Top Value: " + topValue);
            int count = stack.Count(); // count should be 2
            Console.WriteLine("Count: " + count);
            bool contains2 = stack.Contains(2); // contains2 should be true
            Console.WriteLine("Contains 2: " + contains2);
            stack.Clear(); // stack should be empty now
            Console.WriteLine("Count after clear: " + stack.Count());

        }
    }
}
