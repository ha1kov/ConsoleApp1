//1
// const int size = 10;
//
// int[] numbers = new int[size];
// Random random = new Random();
// for (int i = 0; i < numbers.Length; i++)
// {
//     numbers[i] = random.Next(5, 56);
//     Console.WriteLine(numbers[i]);
// }
//
// int even = 0;
// for (int i = 0; i < numbers.Length; i++)
// {
//     if (numbers[i] % 2 != 0)
//     {
//         even++;
//     }
// }
// Console.WriteLine($"\neven nums: {even}\n");

//2
// const int size = 12;
//
//  int[] numbers = new int[size];
//  Random random = new Random();
//
//  Console.WriteLine("first array:");
//  for (int i = 0; i < numbers.Length; i++)
//  {
//      numbers[i] = random.Next(-15, 25);
//      Console.Write(numbers[i] + " ");
//      if (numbers[i] > 10) numbers[i] = 10;
//  }
//
//  Console.WriteLine();
//  Console.WriteLine("\nsecond array:");
//  for (int i = 0; i < numbers.Length; i++)
//  {
//      Console.Write(numbers[i] + " ");
//  }

//3
// const int size = 15;
//
// int[] numbers = new int[size];
// Random random = new Random();
//
//
// Console.WriteLine("array:");
// for (int i = 0; i < numbers.Length; i++)
// {
//     numbers[i] = random.Next(-50, 51);
//     Console.Write(numbers[i] + " ");
// }
//
// int mix = numbers[0];
// int minin = 0;
//
// for (int i = 1; i < numbers.Length; i++)
// {
//     if (numbers[i] < mix)
//     {
//         mix = numbers[i];
//         minin = i;
//     }
// }
//
// Console.WriteLine($"\nMin num is {mix} and index of this num is {minin}");
//

// int[] array1 = { 10, 456, -7, 0, -2345, 23544, 3432 };
// int[] array2 = new int[array1.Length];
// int num = 0;
//
// foreach (int i in array1)
//     if (i < 0) array2[num++] = i;
//
// foreach (int i in array1)
//     if (i == 0) array2[num++] = i;
//
// foreach (int i in array1)
//     if (i > 0) array2[num++] = i;
//
// for (int i = 0; i < num; i++)
// {
//     Console.Write(array2[i]);
//     if (i < num - 1)
//         Console.Write(", ");
// }
// Console.WriteLine();

// const int size = 20;
// int[] numbers = new int[size];
// int[] numbers2 = new int[numbers.Length];
// int sum = 0;
// Random random = new Random();
// for (int i = 0; i < numbers.Length; i++)
// {
//     numbers[i] = random.Next(1, 101);
//     Console.Write(numbers[i] + " ");
// }

// const int size = 20;
// int[] numbers = new int[size];
// Random random = new Random();
// int sum = 0;
//
// Console.WriteLine();
// for (int i = 0; i < numbers.Length; i++)
// {
//     numbers[i] = random.Next(1, 101);
//     Console.Write(numbers[i] + " ");
//     
//     if (numbers[i] >= 30 && numbers[i] <= 70)
//     {
//         sum += numbers[i];
//     }
// }
//
// Console.WriteLine($"\nsum {sum}");