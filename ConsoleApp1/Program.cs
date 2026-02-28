using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("введи n");
            int n = int.Parse(Console.ReadLine());
            if (n<=0)
            {
                Console.WriteLine("ошибка число должно быть больше нуля");
                return;
            }
            Stack<int> stack = new Stack<int>();
            for (int i=1;i<=n;i++)
            {
                stack.Push(i);
            }
            Console.WriteLine("размерность стека "+stack.Count);
            Console.WriteLine("Верхний элемент стека " + stack.Peek());
            
            Console.WriteLine("содержимое стека");
            while(stack.Count>0)
            {
                Console.Write(stack.Pop()+" ");
            }
            Console.WriteLine("\nновая размерность стека "+stack.Count);
            Console.ReadLine();
        }
    }
}
