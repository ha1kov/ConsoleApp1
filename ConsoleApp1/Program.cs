// // string name = Console.ReadLine(); // зчитує рядочок з консолі
// // string surname = Console.ReadLinel();
// // int age = Convert. ToInt32(Console.ReadLine());
// // int height = int.Parse(Console.ReadLine());
//
// // Console.ReadLine() завжди отримує дані у типі string
// //для переведення в інший тип використовуємо conver
// // double radius = Convert.ToDouble(Console.ReadLine());
// // double area = Math.Pow(radius, 2) * Math.PI;
// // double perimetr = 2 * Math.PI * radius;
// //
// // Console.WriteLine($"Area {area}, perimetr {perimetr}");
//
// // double grivnya = Convert.ToDouble(Console.ReadLine());
// // Console.WriteLine(grivnya / 42);
//
// // double santi = Convert.ToDouble(Console.ReadLine());
// // Console.WriteLine(santi / 2.54);
//
//
// /*
//
// */
// // Console.WriteLine("enter your age:");
// // int age = Convert.ToInt32(Console.ReadLine());
// //
// // if (age >= 18)
// // {
// //     Console.WriteLine("you are adult");
// // }
// // else
// // {
// //     Console.WriteLine($"you need (18 - age)");
// // }
// // Console.WriteLine("enter your mark");
// // int mark = Convert.ToInt32(Console.ReadLine());
// // if (mark == 12)
// // {
// //     Console.WriteLine("Perfect");
// // }
// // else if (mark == 11)
// // {
// //     Console.WriteLine("good job");
// // }
// // else if (mark == 10)
// // {
// //     Console.WriteLine("Not bad");
// // }
// // else if (mark < 9)
// // {
// //     Console.WriteLine("work harder");
// // }
// // else
// // {
// //     Console.WriteLine("out of the marklist");
// // }
//
// //else if (4<=
// //&& = and
// // || = or
// // Console.Write("enter your age: ");
// // int age = Convert.ToInt32(Console.ReadLine());
// // Console.Write("enter your gender(Male or Female): ");
// // string gen = Console.ReadLine();
// //
// // if (gen == "Male" && age > 65)
// // {
// //     Console.WriteLine("go to nursing home");
// // }
// // else if (gen ==  "Female" && age > 60)
// // {
// //     Console.WriteLine("go to nursing home");
// // }
// // else
// // {
// // Console.WriteLine("go to work");
// // }
//
// // Console.Write("enter your age: ");
// // int age = Convert.ToInt32(Console.ReadLine());
// // Console.Write("enter your gender(Male or Female): ");
// // string gen = Console.ReadLine();
// //
// // if (gen == "Male" && age > 65 || gen ==  "Female" && age > 60)
// // {
// //     Console.WriteLine("go to nursing home");
// // }
// // else
// // {
// //     Console.WriteLine("go to work");
// // }
//
//
// // Console.Write("enter num: ");
// // int num = Convert.ToInt32(Console.ReadLine());
// //
// // if (num >= 0 && num <= 20 || num <= 40 && num >= 50)
// // {
// //     Console.WriteLine("You entered a number between 0 and 20 or between 40 and 50");
// // }
// // else
// // {
// //     Console.WriteLine("out of the track");
// // }
//
// Console.Write("enter side a: ");
// int a = Convert.ToInt32(Console.ReadLine());
//
// Console.Write("Enter side b: ");
// int b = Convert.ToInt32(Console.ReadLine());
//
// Console.Write("enter side c: ");
// int c = Convert.ToInt32(Console.ReadLine());
//
// if (Math.Pow(c, 2) == Math.Pow(a, 2) + Math.Pow(b, 2))
// {
//     Console.WriteLine("yees");
// }
// else if (Math.Pow(b, 2) == Math.Pow(c, 2) + Math.Pow(a, 2))
// {
//     Console.WriteLine("yees");
// }
// else if (Math.Pow(a, 2) == Math.Pow(c, 2) + Math.Pow(b, 2))
// {
//     Console.WriteLine("yees");
// }
// else
// {
//     Console.WriteLine("no");
// }



// int money = int.Parse(Console.ReadLine());
// int price = int.Parse(Console.ReadLine());
//
// Console.WriteLine($"Count of Iphones 17 pro max");
// Console.WriteLine($"Remaind money: {money % price}");
//
// // % операція пошуку залишку від цілого ділення
//
// Console.WriteLine($"enter num");
// int num = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine("enter num");
// int num = Convert.ToInt32(Console.ReadLine());
//
// if (num % 2 == 0)
// {
//     Console.WriteLine("even");
// }
// else if (num % 2 < 0)
// {
//     Console.WriteLine("odd");
// }
// else
// {
//     Console.WriteLine("error");
// }



// Console.WriteLine("enter num1");
// int num1 = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("enter num2");
// int num2 = Convert.ToInt32(Console.ReadLine());
// if (num1 < num2)
// {
//     Console.WriteLine($"{num2}");
// }
// else if (num1 > num2);
// {
//     Console.WriteLine($"{num1}");
// }

//Цикли
//while, do-while, for,foreach

// int count = 0;
// while (count < 20)
// {
//     if (count % 3 != 0 && count % 5 != 0 && count % 7 != 0)
//     {
//         Console.WriteLine(count);
//     }
//     count++;
// }

// number++; //постфіксний інкремент - це збільшення на 1  
// number--; //постфіксний декремент - це зменшення на 1
//
// ++number; //профіксний інкрмент - це збільшення на 1
// --number; //профіксний декремент - це зменшення на 1

// int number1 = 10;
// int number2 = 10;
// Console.WriteLine(++number1);
// Console.WriteLine(number2++);

// Console.Write("enter num1: ");
// int num = Convert.ToInt32(Console.ReadLine());
// Console.Write("enter num2: ");
// int num2 = Convert.ToInt32(Console.ReadLine());
// int sum = 0;
// while (num <= num2)
// {
//     sum += num;
//     num++;
// }
//
// Console.WriteLine(sum);
//
// string numberStr = Console.ReadLine();
//
// char[] temp = numberStr.ToCharArray();
//
// Array.Reverse();
//синтаксичний цукор - це конструкції в мові програмування які дозволяють вирішувати проблеми простіше та елегантніше

// using System.ComponentModel.DataAnnotations;
//
// for (int i = 0; i < 20; i++)
// {
//     
// }
//
// for (початкове значення: умова продовження: зміна поч знач)
// {

// for (int i = 1; i < 20; i++)
// {
//     if (i % 3 != 0 && i % 5 != 0 && i % 7 != 0)
//     {
//         Console.WriteLine(i);
//     }
// }


// int value;
//
// while (true)
// {
//     Console.Write("Enter your age ");
//     value = Convert.ToInt32(Console.ReadLine());
//     if (value >= 18) ;
//     {
//         break; // завершує найбільший цикл
//     }
// }
//
// // do-while
// int age2;
// do
// {
//     Console.Write("Enter your age ");
//     age2 = Convert.ToInt32(Console.ReadLine());
// } while (age2 >= 18);
// Console.WriteLine($"Your age is {age2}");
// // do-while - цикл післяумовною - це означає, що тіло циклу буде виконовутися мінімум 1 раз
// // а вже потім буде відбуватися перевірка
//
//
// Console.WriteLine("enter num1");
// int num1 = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("enter num2");
// int num2 = Convert.ToInt32(Console.ReadLine());

// //масив - це сукупність однотипних елементів які розташовані в памяті непреривним блоком і мають спільну назву
// //проблема які вирішують масиви - це можливість не придумувати велику кількість назв для змінних
//
// Console.Write("Enter size of array");
// int size = int.Parse(Console.ReadLine());
// int[] numbers = new int[size];
// // cтворюємо масив з назвою arr розміром size
// //основний інструмент для роботи з масивом - це for 
// for (int i = 0; i < size; i++)
// {
//     Console.Write($"arr[{i}]: ");
//     arr[i] = int.Parse(Console.ReadLine());
// }
// Console.WriteLine();
// Console.WriteLine();
// Console.WriteLine();
//
// for (int i = 0; i < size; i++)
// {
//     Console.Write($"arr[{i}] = {arr[i]}");
//     
// }
//
//

//
// const int size = 20;
//
// int[] numbers = new int[size];
// Random random = new Random();
// for (int i = 0; i < numbers.Length; i++)
// {
//     numbers[i] = random.Next(-100, 100);
//     Console.WriteLine();
// }
//
// for (int i = numbers.Length - 1; i >= 0; i--)
// {
//     Console.WriteLine($"numbers[{i}]: {numbers[i]}");
// }

// int[] numbers = {5, 10, 15, 20, 25};
// int sum = 0;
//
// for (int i = 0; i < numbers.Length; i++)
// {
//     sum += numbers[i];
// }
//
// double average = (double)sum / numbers.Length;
// Console.WriteLine("average: " + average);

// int[] numbers = {5, 10, 15, 20, 25};
// int sum = 0;
//
// for (int i = 0; i < numbers.Length; i++)
// {
//     sum += numbers[i];
// }
//
// double average = (double)sum / numbers.Length;
// Console.WriteLine("average: " + average);
//
// using System.Text;
//
// const = int size = 15;
// int [] arr = new int[size]
//
// Random random = new Random();
//
// StringBuilder stringBuilder = new StringBuilder();
// //string в С# імютабельний
// for (int i = 0; i < size; i++)
// {
//     arr[i] = random.Next(-100, 101);
//     stringBuilder.Append($"arr[i] ");
// }
//
// int Posetive = 0;
// int Negative = 0;
// foreach (var item in arr)
// {
//     if (item > 0)
//     {
//         Posetive++;
//     }
//     
//     if (item < 0)
//     { 
//         Negative++;
//     }
//     
// }
//
// int indexMin = 0;
// int indexMax = 0;
// int minElement = arr[indexMin];
// int maxElement = arr[indexMax];
//
// for  (int i = 0; i < arr.Length; i++);
// {
//     
// }
//
// int diffrenece = arr[indexMax] - arr[indexMin];
// Console.WriteLine($"Diffrence: {diffrenece}");
//
//
// for (int i = minElement; i <= maxElement; i++)

//функція - це іменованний блок коду, концепція повторного використнання коду
// DRY - dont repeat yourself
//KISS - keep it simple stupid 
//Парадигма - це система поглядів та підходів для вирішення задач у праграмуванні
//Парадигма процедурного програмування - це розбиття задачі на підзадачі до досягнення елементарної підзадачі. Алгритмічна декомпозиція

// int Sum(int num1, int num2)
// {
//     int sum = num1 + num2;
//     return sum;
// }

// тип Назва(список вхыдних параметрыв)
//{
//  тіло метода
//}


//написати
// int Max(int num1, int num2)
// {
//     if (num1 < num2)
//     {
//         return num2;
//     }
//     else
//     {
//         return num1;
//     }
// }
//
// int value = Max(12, 98);
// Console.WriteLine(value);
// Console.WriteLine(Max(87, 0));
// int average(int a, int b, int c)
// {
//     int sum = a + b + c;
//     int ave = sum / 3;
//     return ave;
// }
//
// Console.WriteLine($"average: {average(3, 5, 7)}");
//
// int SumFromOneToNumber(int first, int second)
// {
//     int sum = 0;
//     for (int i = first; i <= second ; i++)
//     {
//         sum += i;
//     }
//     return sum;
// }

// int countOfHappyTickets = 0;
// for (int ticket = 1000; ticket < 10000; ticket++)
// {
//     int num1 = ticket / 10000;
//     int num2 = ticket % 10000 / 1000;
//     int num3 = ticket % 1000 / 100;
//     int num4 = ticket % 1000 / 10;
//     int num5 = ticket % 10;
// }
//
// for (int ticket = 1000; ticket < 100000; ticket++)
// {
//     int num1 = ticket / 10000;
//     int num2 = ticket % 10000 / 1000;
//     int num3 = ticket % 1000 / 100;
//     int num4 = ticket % 1000 / 10;
//     int num5 = ticket % 10;
//     if (num1 + num2 == num3 + num4 + num5)
//     {
//         countOfHappyTickets++;
//         Console.WriteLine($"0");
//     }
// }
//
//

// bool IsLuckyTicket(string ticket)
// {
//     if (ticket.Length < 6)
//     {
//         int num1 = Convert.ToInt32(ticket[0]);
//         int num2 = Convert.ToInt32(ticket[0]);
//         int num3 = Convert.ToInt32(ticket[0]);
//         int num4 = Convert.ToInt32(ticket[0]);
//         int num5 = Convert.ToInt32(ticket[0]);
//         int num6 = Convert.ToInt32(ticket[0]);
//         return num1 + num2 + num3 == num4 + num5 + num6;
//     }
//     return false;
// }
//
// Console.WriteLine(IsLuckyTicket(Console.ReadLine()));

// byte, bool short, long, int, float double decimal char string


// int[] array1 = { 9, 0, -7, 0, -2, 23, 3 };
// int[] array2 = new int[array1.Length];
// int num = 0;

// foreach (int i in array1)
//     if (i > 0) array2[num++] = i;
//
// foreach (int i in array1)
//     if (i == 0) array2[num++] = i;
//
// foreach (int i in array1)
//     if (i < 0) array2[num++] = i;
//
// for (int i = 0; i < num]; i++)
// {
//     Console.Write(array2[i]);
//     if (i < num - 1)
//         Console.Write(", ");
// }
// Console.WriteLine();
// int index = 0;
// for (int i = 0; i < array1.Length; i++)
// {
//     if (array1[i] > 0)
//     {
//         array2[index++] = array1[i];
//     }
// }
//
// for (int i = 0; i < array1.Length; i++)
// {
//     if (array1[i] == 0)
//     {
//         array2[index++] = array1[i];
//     }
// }
//
// for (int i = 0; i < array1.Length; i++)
// {
//     if (array1[i] < 0)
//     {
//         array2[index++] = array1[i];
//     }
// }
//
//
// foreach (var item in array2)
// {
//     Console.WriteLine(item);
// }



// int SumFromStartToEnd(int start, int end)
// {
//     int sum = 0;
//     for (int i = start; i < end; i++)
//     {
//         sum += i;
//     }
//     return sum;
// }




//написати функцію яка приймає слова та приймає рядок, які потрібні замінити на ...
//params string[] - це спеціальна конструкція, яка дозволяє
//передавати необмежену кількість параметрів до функції, всі параметри будуть зберігається у масиві

// using System.Text;
//
// string BanHammer(string source, params string[] badwords)
// {
//     string[] wordsFromSource = source.Split(' ');
//     StringBuilder stringBuilder = new StringBuilder();
//     foreach (string word in wordsFromSource)
//     {
//         foreach (string badword in badwords)
//         {
//             if (word.Contains(badWord))
//             {
//                 stringBuilder.Replace(badword);
//             } ;
//         }
//     }

// Car car = new Car();
// car.SetColor("Red");
// Console.WriteLine(car.GetColor());
// class Dimensions
// {
//     private double height;
//     
//     private double width;
//
//     private double length;
// }
//
// // class Car
// // {
// //     Dimensions _dimensions;
// //     
// //     private string _color;
// //
// //     private string _brand;
// //
// //     private string _model;
// //
// //     public void SetColor(string color)
// //     {
// //         _color = color;
// //     }
// //
// //     public string GetColor()
// //     {
// //         return _color;
// //     }
// //     
// //     public void SetBrand(string brand)
// //     {
// //         _brand = brand;
// //     }
// //
// //     public string GetBrand()
// //     {
// //         return _brand;
// //     }
// // }

// клас - це користувацький тип данних, який містить характеристики(поля) та поведінку(методи).
// Поля завжди повинні бути тільки приватними, а методи можуть змінювати їх стан

//властивості
class Car
{
    private Dimensions Dimensions { set; get; };
    
    private string _color { set; get; };

    private string _brand;

    private string _model;


}