using System;

class Program
{
    static void Main()
    {
        double num1 = ReadDouble("Ingrese el primer número:");
        double num2 = ReadDouble("Ingrese el segundo número:");

        Console.WriteLine("Elija una operación (+, -, *, /): ");
        string operacion = Console.ReadLine();

        double resultado = 0;

        switch (operacion)
        {

            case "+":
                resultado = num1 + num2;
                Console.WriteLine("El resultado de la suma es: "+ resultado);
                break;

            case "-":
                resultado = num1 - num2;
                Console.WriteLine("El resultado de la resta es: "+ resultado);
                break;

            case "*":
                resultado = num1 * num2;
                Console.WriteLine("El resultado de la multiplicación es: "+ resultado);
                break;

            case "/":
                if (num2 != 0)
                {
                    resultado = num1 / num2;
                    Console.WriteLine("El resultado de la divión es: "+ resultado);
                }
                else
                {
                    Console.WriteLine("No se puede dividir por cero");
                    return;
                }
                break;
            default:
                Console.WriteLine("Operación no válida");
                return;
        }
    }

    static double ReadDouble(string prompt)
    {
        double value;
        while (true)
        {
            Console.WriteLine(prompt);
            string input = Console.ReadLine();
            if (double.TryParse(input, out value))
                return value;
            Console.WriteLine("Entrada no válida: ingrese un número válido.");
        }
    }
}