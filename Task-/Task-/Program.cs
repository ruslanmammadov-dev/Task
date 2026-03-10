//int number = Convert.ToInt32(Console.ReadLine());
//if (number > 1 && number < 100)
//{
//    Console.WriteLine(Math.Pow(number, 3));
//}

//string name = Console.ReadLine();
//string surname = Console.ReadLine();

//Console.WriteLine(String.Concat("Welcome,"," ",name," ",surname));

//string name = Console.ReadLine();
//Console.WriteLine(name.Length);

//int number = 7;
//for (int i = 1; i < 101; i++)
//{
//    if (i % 7 == 0)
//    {
//        Console.Write("DIZ ");
//    }
//    else if (i % 10 == 7)
//    {
//        Console.Write("DIZ ");
//    }
//    else
//    {
//        Console.Write(i + " ");
//    }
//}

using System.Drawing;

//Console.ForegroundColor = ConsoleColor.Cyan;
//Console.WriteLine("Meyveni tapmaga calisin. 3 haqqiniza var eks halda program baglanacaq");
//for (int i = 0; i < 3; i++)
//{
//    Console.ForegroundColor = ConsoleColor.Cyan;
//    string word = Console.ReadLine();
//    string fruit = "Alma";
//    if (word.ToLower() == "alma")
//    {
//        Console.ForegroundColor = ConsoleColor.Green;
//        Console.WriteLine("WON!");
//        Console.ForegroundColor = ConsoleColor.Black;
//        break;
//    }
//    else
//    {
//        Console.ForegroundColor = ConsoleColor.Red;
//        Console.WriteLine("SEHVDIR!");
//        Console.ForegroundColor = ConsoleColor.Black;
//    }
//}
//Environment.Exit(0);

int[][] matrix1 = new int[3][];

//matrix1[0][1] = 5;
//matrix1[0][2] = 5; 
//matrix1[0][3] = 5;

matrix1[0] = [1, 2, 3];
matrix1[1] = [1, 2, 3];
matrix1[2] = [1, 2, 3];
Console.WriteLine(matrix1[2][2]);