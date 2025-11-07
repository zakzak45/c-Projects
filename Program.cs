using System;
using System.Data;


class Program
{

   

static char Operation(char[] Operations)
{
    if (Operations.Length == 0)
        return '\0';

    Random rand = new Random();
    return Operations[rand.Next(Operations.Length)];
}

    static void Main()
    {
        char[] operations = { '+', '-', '*', '=', '/'};
        Console.WriteLine("Enter the first  number ");
        int number1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter a second number");
        int number2 = Convert.ToInt32(Console.ReadLine());
        char Operand = Operation(operations);
        if (Operand == '+')
        {   Console.WriteLine("answer");
            Console.WriteLine(number1+number2);
        }else if (Operand == '-')
        {
            Console.WriteLine("answer");
            Console.WriteLine(number1-number2);
        }else if(Operand == '*')
        {
            Console.WriteLine("answer");
            Console.WriteLine(number1*number2);
        }else if (Operand=='/')
        {
            Console.WriteLine("answer");
            Console.WriteLine(number1/number2);
        }else if (Operand== '=')
        {
            Console.WriteLine("first number");
            Console.WriteLine(number1);
            Console.WriteLine("second number");
            Console.WriteLine(number2);
        }

    }
}