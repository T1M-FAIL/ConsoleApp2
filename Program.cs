using System;

namespace SortArrayApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("СОРТИРОВКА МАССИВА (МЕТОД ВЫБОРА)");
            Console.WriteLine("Демонстрационный пример для GitHub");

            // Инициализация массива
            int[] nums = { 64, 25, 12, 22, 11 };

            // Вывод исходного массива
            Console.Write("Исходный массив: ");
            PrintArray(nums);

            // Сортировка выбором
            SelectionSort(nums);

            // Вывод результата
            Console.Write("Отсортированный массив: ");
            PrintArray(nums);
        }

        // Алгоритм сортировки выбором
        static void SelectionSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int minIndex = i;

                // Поиск минимального элемента
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[minIndex])
                        minIndex = j;
                }

                // Обмен элементов
                if (minIndex != i)
                {
                    int temp = arr[i];
                    arr[i] = arr[minIndex];
                    arr[minIndex] = temp;
                }
            }
        }

        // Вывод массива (как в PDF с разделителями)
        static void PrintArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i]);
                if (i < arr.Length - 1)
                    Console.Write(" | ");
            }
            Console.WriteLine();
        }
    }
}

