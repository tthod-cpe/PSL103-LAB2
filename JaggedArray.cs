using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace JaggedArray
{
    internal class JaggedArray
    {
        static void Main(string[] args)
        {
            int[][] mainArr = new int[3][];
            mainArr[0] = new int[2] {11 ,12};
            mainArr[1] = new int[3] { 0, 1, 13, };
            mainArr[2] = new int[5] { 5, 6, 8, 14, 15 };
            for (int i = 0; i < mainArr.Length; ++i)
            {
                Console.Write("Main({0}):, Sub : ", i);
                for (int j = 0; j < mainArr[i].Length; ++j)
                {
                    Console.Write("\t {0}", mainArr[i][j]);
                }
                Console.WriteLine("\n");
            }
            Console.ReadLine();
        }
    }
}
