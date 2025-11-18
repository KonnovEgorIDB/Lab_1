using System;
using System.IO;

namespace css
{
    class Program
    {
        static void Main(string[] args)
        {
            TextWriter save_out = Console.Out;
            TextReader save_in = Console.In;

            var new_out = new StreamWriter(@"output.txt");
            var new_in = new StreamReader(@"input.txt");

            Console.SetOut(new_out);
            Console.SetIn(new_in);

            double X, Z;
            int t, N;
            Z = 0;
            
            X = Convert.ToDouble(Console.ReadLine());
            N = Convert.ToInt32(Console.ReadLine());
            t = Convert.ToInt32(Console.ReadLine());

            switch (t)
            {
                case 0:
                    For_cicle(X, N, Z);
                    break;
                case 1:
                    While_cicle(X, N, Z);
                    break;
                case 2:
                    Do_while_cicle(X, N, Z);
                    break;
                default:
                    Console.WriteLine("ERROR");
                    break;
            }

            Console.SetOut(save_out);
            Console.SetIn(save_in);
            new_out.Close();
            new_in.Close();
        }

        static void For_cicle(double X, int N, double Z)
        {
            int step;
            for(int i = 0; i <= N; i++)
            {
                step = i;
                
                if(i % 2 != 0)
                    Z -= Math.Pow(X, i) / ((step + 1) * (step + 3));
                else
                    Z += Math.Pow(X, i) / ((step + 1) * (step + 3));

            }
            Console.WriteLine(String.Format("{0:0.00000}", Z));
        }

        static void While_cicle(double X, int N, double Z)
        {
            int i = 0;
            int step;
            while(i <= N) {
                step = i;
                
                if(i % 2 != 0)
                    Z -= Math.Pow(X, i) / ((step + 1) * (step + 3));
                else
                    Z += Math.Pow(X, i) / ((step + 1) * (step + 3));
                i++;
            }
            Console.WriteLine(String.Format("{0:0.00000}", Z));
        }

        static void Do_while_cicle(double X, int N, double Z)
        {
            int i = 0;
            int step;
            do
            {
                step = i;
                if(i % 2 != 0)
                    Z -= Math.Pow(X, i) / ((step + 1) * (step + 3));
                else
                    Z += Math.Pow(X, i) / ((step + 1) * (step + 3));
                i++;
                
            } while (i <= N);
            Console.WriteLine(String.Format("{0:0.00000}", Z));
        }
    }
}