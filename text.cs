using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace text
{
    internal class text
    {
        static void Main(string[] args)
        {
            int[,] score = new int[5, 4];
            int total;

            for (int i = 0; i < 5; i++)
            {
                total = 0;
                Console.WriteLine("นักเรียนคนที่ {0}", i + 1);

                Console.Write("คะแนนเข้าเรียน (10): ");
                score[i, 0] = int.Parse(Console.ReadLine());
                total += score[i, 0];

                Console.Write("คะแนนสอบกลางภาค (30): ");
                score[i, 1] = int.Parse(Console.ReadLine());
                total += score[i, 1];

                Console.Write("คะแนนสอบปลายภาค (40): ");
                score[i, 2] = int.Parse(Console.ReadLine());
                total += score[i, 2];

                Console.Write("คะแนนเก็บ (20): ");
                score[i, 3] = int.Parse(Console.ReadLine());
                total += score[i, 3];

                Console.WriteLine("คะแนนรวมของนักเรียนคนที่ {0} = {1}", i + 1, total);
                Console.WriteLine("----------------------------");
                Console.WriteLine("");
                Console.WriteLine("");

            }
            Console.WriteLine("สรุปคะแนนรวม");
            for (int i = 0; i < 5; i++)
            {
                total = 0;
                for (int j = 0; j < 4; j++)
                {
                    total += score[i, j];
                }

                Console.WriteLine("นักเรียนคนที่ {0} ได้คะแนนรวม = {1}", i + 1, total);
            }
            Console.ReadKey();
        }
    }
}
