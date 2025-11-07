using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using String = System.String;

namespace labb3 {

    internal class MyMethods
    { 
        public static bool Exit()
        {
            Console.WriteLine("Вы действительно хотите выйти? \n Введите \"д\"-если да или \"н\"- если нет");
            string yesOrNo = Console.ReadLine();
            while (yesOrNo != "д" && yesOrNo != "н")
            {
                Console.WriteLine("Ошибка!Повторите ввод");
                yesOrNo = Console.ReadLine();
            }
            if (yesOrNo == "д")
            {
                return true;
            }
            return false;
        }
        public static double Calculation(double a)
        {
            const double E = 2.718281;
            double onePart = Math.Sin(a) + Math.Tan(2 * a);
            double twoPart = Math.Log(Math.Pow(E, 2), 3);
            double twoPartInTheSquare = twoPart;  //Math.Pow(twoPart,0.5);
            double f = onePart / twoPartInTheSquare;
            string sAnswer = String.Format("{0:f2}", f);
            double answer = double.Parse(sAnswer);
            return answer;
        }
        public static void CountMistake(double answer)
        {
            for (int r = 1; r < 4; r++)
            {
                Console.WriteLine("Введите ответ для примера (Sin(a)+Tan(2a))/Log3(e^2)");
                double userAnswer = ReadDouble();
                if (userAnswer == answer)
                {
                    Console.WriteLine("Ответ верный");
                    r = 4;
                }
                else
                {
                    Console.WriteLine("Ответ неверный");
                    Console.WriteLine("Осталось попыток:" + (3 - r));

                }


            }
            Console.WriteLine($"Правильный ответ: {answer}");
        }
        public static void Case1()
        {

            Console.WriteLine("Вы открыли игру \"Отгадай ответ\"");
            
            Console.WriteLine("Введите значения для a");
            double a = ReadDouble();
            double answer = Calculation(a);

            MyMethods.CountMistake(answer);
            

        }
        public static void Author()
        {
            Console.WriteLine("Об авторе: Шибуня Юлия Сергеевна \n группа 6106-090301D");
        }
        public static int[] CreateArray(int n)
        {
            Random random = new Random();
            int[] ar = new int[n];
            for (int i = 0; i < n; i++)
            {
                ar[i] = random.Next();
            }
            return ar;
        }
        public static int[] CopyAr(int[] ar)
        {
            int[] ar2 = new int[ar.Length];
            for (int i = 0; i<ar.Length; i++)
            {
                ar2[i] = ar[i];
            }
            return ar2;
        }
        public static void ChooseSort(int[] ar3)
        {
            int n = ar3.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int min_idx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (ar3[j] < ar3[min_idx])
                    {
                        min_idx = j;
                    }
                }
                int t = ar3[min_idx];
                ar3[min_idx] = ar3[i];
                ar3[i] = t;
            }
        }
        public static double ReadDouble()
        {
            double value;
            while (!double.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine("Введите число!!!");
            }
            return value;
        }
        public static void ReadInt(out int value)
        {
            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine("Введите число!!!");
            }
        }
        public static void ReadSizeAr(out int value)
        {
            while (!int.TryParse(Console.ReadLine(), out value) || value <= 0)
            {
                Console.WriteLine("Введите размер массива (размер массива должен быть целым числом больше нуля!)");
            }
           
        }
         public static int[] BubbleSort(int[] ar2)
        {
            int a;
            for (int i = 0; i < ar2.Length; i++)
            {
                for (int j = i + 1; j < ar2.Length; j++)
                {
                    if (ar2[i] > ar2[j])
                    {
                        a = ar2[i];
                        ar2[i] = ar2[j];
                        ar2[j] = a;
                    }
                }
            }
            return ar2;
        }
        public static void WriteAr(int[] array)
        {
            int n = array.Length;
            if (n > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            else
            {
                Console.WriteLine("array:");
                for (int x = 0; x < array.Length; x++)
                {
                    Console.WriteLine($" [{x}]={array[x]}");
                }
                Console.WriteLine();
            }
                
        }

        public static void Case3()
        {
            Console.WriteLine("Введите размер массива(n) \nЧисло должно быть целым \nПосле размера 10 массив не выводится");
            int n = 0;
            MyMethods.ReadSizeAr(out n);


            int[] array = MyMethods.CreateArray(n);
            if (n > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            else labb3.MyMethods.WriteAr(array);

            
            int[] arrayCopy = labb3.MyMethods.CopyAr(array);


            Stopwatch time = new Stopwatch();
            time.Start();
            labb3.MyMethods.BubbleSort(array);
            time.Stop();

            Console.WriteLine("Сортировка пузырьком:");
            Console.WriteLine($"Время сортировки:{time.Elapsed.TotalMilliseconds} мс");
            labb3.MyMethods.WriteAr(array);


            time.Reset();

            time.Start();
            labb3.MyMethods.ChooseSort(arrayCopy);
            time.Stop();
            Console.WriteLine("Сортировка выбором:");
            Console.WriteLine($"Время сортировки:{time.Elapsed.TotalMilliseconds} мс");
            labb3.MyMethods.WriteAr(arrayCopy);

        }




    }
}
