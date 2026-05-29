using System;

namespace SortArrayApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("СОРТИРОВКА МАССИВА (МЕТОД ВЫБОРА)");
            Console.WriteLine("Демонстрационный пример для GitHub");  // ← НОВАЯ СТРОКА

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

            // ↓↓↓ НОВЫЙ КОД (3 строки) ↓↓↓
            // Дополнительная информация о массиве
            ShowArrayInfo(nums);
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

        // ↓↓↓ НОВЫЙ МЕТОД (весь метод) ↓↓↓
        // Дополнительная информация о массиве
        static void ShowArrayInfo(int[] arr)
        {
            Console.WriteLine();
            Console.WriteLine("--- ИНФОРМАЦИЯ О МАССИВЕ ---");
            Console.WriteLine($"Длина массива: {arr.Length}");
            Console.WriteLine($"Минимальный элемент: {arr[0]}");
            Console.WriteLine($"Максимальный элемент: {arr[arr.Length - 1]}");
        }
    }
}

