using System;

namespace OperacionesMatrices
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] A = new int[3, 3];
            int[,] B = new int[3, 3];
            int[,] C = new int[3, 3];

            Console.WriteLine("INGRESO DE VALORES PARA MATRIZ A");
            LlenarMatriz(A);

            Console.WriteLine("\nINGRESO DE VALORES PARA MATRIZ B");
            LlenarMatriz(B);

            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("OPERACIONES CON MATRICES 3x3");
                Console.WriteLine("1. Suma");
                Console.WriteLine("2. Resta");
                Console.WriteLine("3. Multiplicación");
                Console.WriteLine("4. División (elemento por elemento)");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                opcion = LeerEntero();

                switch (opcion)
                {
                    case 1:
                        C = Sumar(A, B);
                        Console.WriteLine("\nResultado de la SUMA:");
                        MostrarMatriz(C);
                        break;

                    case 2:
                        C = Restar(A, B);
                        Console.WriteLine("\nResultado de la RESTA:");
                        MostrarMatriz(C);
                        break;

                    case 3:
                        C = Multiplicar(A, B);
                        Console.WriteLine("\nResultado de la MULTIPLICACIÓN:");
                        MostrarMatriz(C);
                        break;

                    case 4:
                        C = Dividir(A, B);
                        Console.WriteLine("\nResultado de la DIVISIÓN:");
                        MostrarMatriz(C);
                        break;

                    case 5:
                        Console.WriteLine("\nSaliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                if (opcion != 5)
                {
                    Console.WriteLine("\nPresiona ENTER para continuar...");
                    Console.ReadLine();
                }

            } while (opcion != 5);
        }

        // -MÉTODOS 

        static void LlenarMatriz(int[,] M)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"[{i},{j}]: ");
                    M[i, j] = LeerEntero();
                }
            }
        }

        static int LeerEntero()
        {
            int valor;
            while (!int.TryParse(Console.ReadLine(), out valor))
            {
                Console.Write("Entrada inválida. Intenta otra vez: ");
            }
            return valor;
        }

        static void MostrarMatriz(int[,] M)
        {
            Console.WriteLine();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(M[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        // Suma 
        static int[,] Sumar(int[,] A, int[,] B)
        {
            int[,] R = new int[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    R[i, j] = A[i, j] + B[i, j];

            return R;
        }

        //  Resta
        static int[,] Restar(int[,] A, int[,] B)
        {
            int[,] R = new int[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    R[i, j] = A[i, j] - B[i, j];

            return R;
        }

        // Multiplicación 
        static int[,] Multiplicar(int[,] A, int[,] B)
        {
            int[,] R = new int[3, 3];

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int suma = 0;
                    for (int k = 0; k < 3; k++)
                    {
                        suma += A[i, k] * B[k, j];
                    }
                    R[i, j] = suma;
                }
            }

            return R;
        }

        // División 
        static int[,] Dividir(int[,] A, int[,] B)
        {
            int[,] R = new int[3, 3];

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (B[i, j] == 0)
                    {
                        Console.WriteLine($"Advertencia: División por 0 en [{i},{j}] → Se coloca 0");
                        R[i, j] = 0;
                    }
                    else
                    {
                        R[i, j] = A[i, j] / B[i, j];
                    }
                }
            }

            return R;
        }
    }
}
