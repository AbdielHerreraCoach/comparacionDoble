using System;

class Program
{
    static void Main()
    {
        int[] numeros = { 4, 95, 2, 15, 50 };
        int mayor;

        for (int i = 0; i < numeros.Length; i++)
        {
            mayor = numeros[i];
            bool esMayor = true;

            for (int j = 0; j < numeros.Length; j++)
            {
                if (numeros[j] > mayor)
                {
                    esMayor = false;
                    break;
                }
            }

            if (esMayor)
            {
                Console.WriteLine("El número mayor es: " + mayor);
                break;
            }
        }

        Console.ReadKey();
    }
}
