using System;
using System.Diagnostics; 
using System.Security.Cryptography.X509Certificates;
namespace labb3
{
    class Program
    {
        class FileName
        {
            static void Main(string[] args)
            {
                while (true)
                {
                    Console.WriteLine("1. Игра \"Отгадай ответ\" \n2. Об авторе \n3. Сортировка массива \n4. Выход");
                    int number = 0;
                    MyMethods.ReadInt(out number);               
                    switch (number)
                    {
                        case 1:
                            {
                                MyMethods.Case1();
                                break;
                            }
                        case 2:
                            {
                                MyMethods.Author();
                                break;
                            }
                        case 4:
                            bool isExit = MyMethods.Exit();
                            if (isExit)
                            {
                                Environment.Exit(0);
                            }
                            break;
                        case 3:
                            {
                                MyMethods.Case3();
                                break;

                                
                            }



                    }
                }
            }
        }
    }
}