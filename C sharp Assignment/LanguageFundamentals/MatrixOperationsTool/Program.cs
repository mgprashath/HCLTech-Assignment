using System;

namespace MatrixOperationsTool
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                while (true)
                {
                    Console.WriteLine("Matrix operation tool (integer only)");
                    Console.WriteLine("=========================");
                    Console.WriteLine("");
                    Console.WriteLine("You will be prompted to enter two matrices.");
                    Console.WriteLine("Enter 1 to Continue");
                    Console.WriteLine("Enter 2 to Quit ");
                    string? exitInput = Console.ReadLine();
                    
                    switch (exitInput)
                    {
                        case "1":
                            break;
                        case "2":
                            Console.WriteLine("Exiting...");
                            return;
                        default:
                            Console.WriteLine("");
                            Console.WriteLine("Invalid Choice");
                            Console.WriteLine("");
                            continue;
                    }

                    Console.WriteLine("Enter Matrix 1");
                    int[,] matrix1 = GetMatrixElements();
                    Console.WriteLine("");
                    DisplayMatrix("Matrix 1", matrix1);
                    Console.WriteLine("");
                    Console.WriteLine("Enter Matrix 2");
                    int[,] matrix2 = GetMatrixElements();
                    DisplayMatrix("Matrix 2", matrix2);
                    Console.WriteLine("");
                    Console.WriteLine("--------------------------");

                    Console.WriteLine("Choose an operation:");
                    Console.WriteLine("");
                    Console.WriteLine("1. Add Matrices");
                    Console.WriteLine("2. Multiply Matrices");
                    Console.WriteLine("3. Exit");
                    Console.WriteLine("");
                    string? choice = Console.ReadLine();

                    if(choice == null)
                    {
                        Console.WriteLine("");
                        Console.WriteLine("Invalid Choice");
                        Console.WriteLine("");
                        continue;
                    }

                    if (choice != "1" && choice != "2" && choice != "3")
                    {
                        Console.WriteLine("");
                        Console.WriteLine("Invalid Choice");
                        Console.WriteLine("");
                        continue;
                    }

                    switch (choice)
                    {
                        case "1":                            
                            int[,] result = AddMatrix(matrix1, matrix2);
                            Console.WriteLine("");
                            Console.WriteLine("Matrix Addition Result");
                            DisplayMatrix("Result", result);                            
                            Console.WriteLine("--------------------------");
                            Console.WriteLine("");
                            break;
                        case "2":
                            int[,] result2 = MultiplyMatrix(matrix1, matrix2);
                            Console.WriteLine("");
                            Console.WriteLine("Matrix Multiplication Result");
                            DisplayMatrix("Result", result2);
                            Console.WriteLine("--------------------------");
                            Console.WriteLine("");
                            break;
                        case "3":
                            Console.WriteLine("Exiting...");
                            return;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                }
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("");
                Console.WriteLine("=================================");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }

        public static int[,] GetMatrixElements()
        {
            while (true)
            {
                Console.Write("Enter number of rows (integer): ");
                if (int.TryParse(Console.ReadLine(), out int rows))
                {
                    Console.Write("Enter number of columns (integer): ");
                    if (int.TryParse(Console.ReadLine(), out int cols))
                    {
                        int[,] matrix = new int[rows, cols];
                        Console.WriteLine($"Enter elements for Matrix (integer):");

                        for (int i = 0; i < rows; i++)
                        {
                            for (int j = 0; j < cols; j++)
                            {
                                Console.Write($"Element [{i},{j}]: ");
                                if (int.TryParse(Console.ReadLine(), out int element))
                                {
                                    matrix[i, j] = element;
                                }
                                else
                                {
                                    Console.WriteLine("Invalid input. Please enter an integer.");
                                    j--;
                                    continue;
                                }
                            }
                        }
                        return matrix;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter an integer.");
                        continue;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter an integer.");
                    continue;
                }

            }
        }

        public static int[,] MultiplyMatrix(int[,] matrix1, int[,] matrix2)
        {
            int rows1 = matrix1.GetLength(0);
            int cols1 = matrix1.GetLength(1);
            int rows2 = matrix2.GetLength(0);
            int cols2 = matrix2.GetLength(1);

            if (cols1 != rows2)
            {
                throw new ArgumentException("Incompatible matrix dimensions");
            }

            int[,] result = new int[rows1, cols2];

            for (int i = 0; i < rows1; i++)
            {
                for (int j = 0; j < cols2; j++)
                {
                    for (int k = 0; k < cols1; k++)
                    {
                        result[i, j] += matrix1[i, k] * matrix2[k, j];
                    }
                }
            }
            return result;
        }

        public static int[,] AddMatrix(int[,] matrix1, int[,] matrix2)
        {
            int rows1 = matrix1.GetLength(0);
            int cols1 = matrix1.GetLength(1);
            int rows2 = matrix2.GetLength(0);
            int cols2 = matrix2.GetLength(1);

            if (rows1 != rows2 || cols1 != cols2)
            {
                throw new ArgumentException("Incompatible matrix dimensions");
            }

            int[,] result = new int[rows1, cols2];

            for (int i = 0; i < rows1; i++)
            {
                for (int j = 0; j < cols2; j++)
                {
                    result[i, j] += matrix1[i, j] + matrix2[i, j];
                }
            }
            return result;
        }

        public static void DisplayMatrix(string title, int[,] inputMatrix)
        {
            int rows = inputMatrix.GetLength(0);
            int cols = inputMatrix.GetLength(1);
            int maxLength = 0;

            if (inputMatrix == null)
            {
                throw new NullReferenceException($"\n{title}: Calculation is not possible");
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    maxLength = Math.Max(maxLength, inputMatrix[i,j].ToString().Length);
                }
            }

            for (int i = 0; i < rows; i++)
            {
                Console.Write("[");
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(inputMatrix[i,j].ToString().PadLeft(maxLength,' ') + (j<cols-1?" ":""));
                }
                Console.WriteLine("]");
            }
        }
    }
}