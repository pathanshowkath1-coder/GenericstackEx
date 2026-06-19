using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericstackEx
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> stack = new Stack<string>();
            stack.Push("showkath");
            stack.Push("vaishu");
            stack.Push("Keerthi");
            stack.Push("teju");
            stack.Push("joshna");
            Console.WriteLine("Stack elements are:");
            foreach (var item in stack)
            {
                Console.WriteLine(item);
               
            }
            Console.WriteLine("pop an element"+ stack.Pop());
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("peek an element" + stack.Peek());
            Console.WriteLine("count" + stack.Count);
            stack.Clear();
            Console.WriteLine("count"+stack.Count);
        }
    }
}
