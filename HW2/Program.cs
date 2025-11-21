using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace HW2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //            Բոլոր խնդիրներում անհրաժեշտ է օգտագործելով մեթոդներ։
            //Նախկան լուծման արդյունքը տպելը անհրաժեշտ է նաև տպել զանգվածը։

            //1. 1 չափանի զանգված -Տրված n երկարության զանգվածում գտնել առավելագույնը և նվազագույնը։

            //int[] arr = CreateMatrix(10,-100,100);

            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.Write(arr[i] + " ");
            //}
            //Console.WriteLine();
            //int max = int.MinValue;
            //int min = int.MaxValue;
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if (arr[i] > max) { max = arr[i]; }
            //    if (arr[i] < min) { min = arr[i]; }
            //}
            //Console.WriteLine($"Max= {max}, Min= {min}");

            //2. 1 չափանի զանգված -Տրված է դրական ամբողջ թվերի զանգված.Պետք է ստեղծել նոր զանգված,որտեղ ինդեքսը ցույց է տալիս թիվը, իսկ պարունակությունը՝ այդ թվի հանդիպումների քանակը։

            //int[] arr = CreateMatrix(10, 1, 10);

            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.Write(arr[i] + " ");
            //}
            //Console.WriteLine();

            //int[] newarr =new int[arr.Length];

            //for (int i = 0; i < arr.Length; i++)
            //{ 
            //    int counter = 0;
            //   for (int j = 0; j < arr.Length; j++)
            //    { 
            //        if (arr[j] == i) { counter++; } 
            //    }
            //    newarr[i] = counter;
            //}

            //for (int i = 0; i < newarr.Length; i++)
            //{
            //    Console.Write(newarr[i] + " ");
            //}
            //Console.WriteLine();

            //3. 2 չափանի զանգված -Տրված nxn երկարության զանգվածում գտնել հիմնական անկյունագծի գումարը և oժանդակ անկյունագծի գումարները, որից հետո գտնել այդ գումարների հարաբերությունը։

            //int[,] arr = CreateMatrix(10, 5, 1, 10);

            //string matrix = "";
            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        matrix += arr[i, j] + "\t";
            //    }
            //    matrix += "\n";

            //}
            //Console.WriteLine(matrix);
            //double sum = 0;
            //double sum1 = 0;
            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        if (i == j)
            //        { sum += arr[i, j]; }

            //     }

            //}

            //sum1 = GetSumSecondaryDiogonal(arr, 1);

            //Console.WriteLine($"The sum of the main diagonal= {sum}{'\n'}The sums of the secondary diagonal= {sum1}{'\n'}The ratio of these sums ={sum / sum1}");


            //4.Տրված է n×n չափանի ամբողջ թվերի մատրիցա։ Գտնել և վերադարձնել օժանդակ անկյունագծի(secondary diagonal) տակ գտնվող բոլոր էլեմենտների գումարը։

            //int[,] arr = CreateMatrix(4, 5, 1, 10);

            //string matrix = "";
            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        matrix += arr[i, j] + "\t";
            //    }
            //    matrix += "\n";

            //}
            //Console.WriteLine(matrix);
            //double sum = GetSumSecondaryDiogonal(arr, 2);
            //Console.WriteLine($"The sum of all elements below the secondary diagonal= {sum}");

            //5. 2 չափանի զանգված -Տրված է n×m չափանի ամբողջ թվերի մատրիցա։ Գրել ծրագիր, որը տրված i և j ինդեքսներով
            //էլեմենտի համար կգտնի նրա բոլոր հարևաններին(մինչև 8 հարևան՝ վերև, ներքև, ձախ, աջ, և 4 անկյունայիններ) և կհաշվի նրանց գումարը.

            ///              Neq short
                        
            int[,] arr = CreateMatrix(4, 5, 1, 10);

            string matrix = "";
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    matrix += arr[i, j] + "\t";
                }
                matrix += "\n";

            }
            Console.WriteLine(matrix);

            int row = arr.GetLength(0);
            int col = arr.GetLength(1);
            int sum;
                for (int i=0;i<arr.GetLength(0);i++)
            {
                for (int j=0;j<arr.GetLength(1);j++)
                {
                    sum=GetSumNeighbors(arr, i, j);
                    Console.WriteLine($"{arr[i,j]} sum of Neighbors= {sum}");
                }
            }
            

        }
        static int[] CreateMatrix(int arrDimension, int RandRrangeMin, int RandRrangeMax)
        {
            Random random = new Random();

            int[] arr = new int[arrDimension];
            for (int i = 0; i < arrDimension; i++)
            {
                arr[i] = random.Next(RandRrangeMin, RandRrangeMax);
            }

            return arr;
        }
        static int[,] CreateMatrix(int x, int y, int RandRrangeMin, int RandRrangeMax)
        {
            Random random = new Random();

            int[,] arr = new int[x, y];
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    arr[i, j] = random.Next(RandRrangeMin, RandRrangeMax);
                }

            }

            return arr;
        }

        static double GetSumSecondaryDiogonal(int[,] arr, int calctype)
        {
            double sum = 0;
            int row = arr.GetLength(0);
            int col = arr.GetLength(1);
            int check = (row > col ? col : row);

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    if (calctype == 1)
                    {
                        if ((j + i) == check - 1)
                        {
                            sum += arr[i, j];
                        }
                    }
                    if (calctype == 2)
                    {
                        if ((j + i) > check - 1)
                        {
                            sum += arr[i, j];
                        }
                    }

                }
            }
            return sum;
        }
        static int GetSumNeighbors(int[,] arr, int row, int col)
        {
            
            int sum = 0;
            string matrix = "";

            for (int ni = -1; ni < 2; ni++)
            { 
              if ((row + ni) < 0 || (row + ni) > arr.GetLength(0) - 1)
                { continue; }
                
                for (int nj = -1;nj < 2;nj++)
                {
                    if ((col + nj) < 0 || (col + nj) > arr.GetLength(1) - 1) 
                    { continue; }
                    
                    if ((row + ni) == row && (col + nj) == col ) { continue; }
                    
                    matrix += arr[row+ni, col+nj]+" ";
                    sum += arr[row + ni, col + nj];
                }

            }
            Console.WriteLine(matrix);
            return sum;
                
        }
                   
  

        

    }
}
