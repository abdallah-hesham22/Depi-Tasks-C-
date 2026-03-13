using System.ComponentModel.Design;

namespace Task_Session3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Console.WriteLine("Enter your number: ");
            //int number = int.Parse(Console.ReadLine());
            //if (number % 3 == 0 && number % 4 == 0)
            //    Console.WriteLine("Yes");
            //else
            //    Console.WriteLine("no");
            #endregion

            #region Question 2
            //Console.WriteLine("Enter your number: ");
            //int number = int.Parse(Console.ReadLine());
            //if (number < 0)
            //    Console.WriteLine("Negative");
            //else
            //    Console.WriteLine("Positive");
            #endregion

            #region Question 3 
            //int num1, num2, num3;
            //Console.WriteLine("Enter your three numbers:");
            //Console.WriteLine("Number 1 : ");
            //num1= int.Parse(Console.ReadLine());
            //Console.WriteLine("Number 2 : ");
            //num2 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Number 3 : ");
            //num3 = int.Parse(Console.ReadLine());
            //int max = 0;
            //if (num1 >= num2 && num1 >= num3)
            //    max = num1;
            //else if (num2>=num3 && num2 >= num1)
            //    max = num2;
            //else 
            //    max = num3;
            //Console.WriteLine("Max:" + max);
            #endregion

            #region Question 4
            //Console.WriteLine("Enter your number: ");
            //int number = int.Parse(Console.ReadLine());
            //if (number % 2 == 0)
            //    Console.WriteLine("Even");
            //else
            //    Console.WriteLine("Odd");
            #endregion

            #region Question 5
            //Console.WriteLine("Enter your char: ");
            //char x = Console.ReadLine()[0];
            //x = char.ToLower(x);
            //if (x == 'a' || x == 'e' || x == 'i' || x == 'o' || x == 'u')
            //    Console.WriteLine("Vowel");
            //else
            //    Console.WriteLine("Constant");
            #endregion

            #region Question 6
            //Console.WriteLine("Enter your number: ");
            //int number = int.Parse(Console.ReadLine());
            //int counter = 1;
            //while (counter <= number)
            //{
            //    Console.Write(counter + " ");
            //    counter++;
            //}
            #endregion

            #region Question 7
            //Console.WriteLine("Enter your number : ");
            //int x = int.Parse(Console.ReadLine());
            //int y = 1;
            //while (y <= 12) 
            //{
            //    Console.Write(x * y + " ");
            //    y += 1;
            //}
            #endregion

            #region Question 8
            //Console.WriteLine("Enter your number: ");
            //int number = int.Parse(Console.ReadLine());
            //int counter = 1;
            //while (counter <= number)
            //{
            //    if (counter %2 == 0)
            //        Console.Write(counter + " ");
            //    counter++;
            //}
            #endregion

            #region Question 9
            //Console.WriteLine("Enter your number : " b);
            //int x = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter your power : ");
            //int y = int.Parse(Console.ReadLine());
            //Console.WriteLine(Math.Pow(x,y));
            #endregion

            #region Question 10
            //Console.WriteLine("Enter Marks of five subjects: ");
            //int m1 = int.Parse(Console.ReadLine());
            //int m2 = int.Parse(Console.ReadLine());
            //int m3 = int.Parse(Console.ReadLine());
            //int m4 = int.Parse(Console.ReadLine());
            //int m5 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Total Msrks :"+ (m1+m2+m3+m4+m5));
            //Console.WriteLine("Averge Marks :"+((m1 + m2 + m3 + m4 + m5)/5));
            //Console.WriteLine("Percentage : " + ((m1 + m2 + m3 + m4 + m5) / 500)*100 + "%");
            #endregion

            #region Question 11
            //Console.WriteLine("Enter Month Number: ");
            //int m = int.Parse(Console.ReadLine());
            //if (m == 1 || m == 3 || m == 5 || m == 7 || m == 8 || m == 10 || m == 12)
            //    Console.WriteLine("31");
            //else if (m == 4 || m == 6 || m == 9 || m == 11)
            //    Console.WriteLine("30");
            //else
            //    Console.WriteLine("28");
            #endregion

            #region Question 12
            //Console.WriteLine("Enter Number 1 : ");
            //int n1 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter Number 2 : ");
            //int n2 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Operation : ");
            //char op = Console.ReadLine()[0];
            //if(op =='+')
            //    Console.WriteLine(n1+n2);
            //else if (op == '-')
            //    Console.WriteLine(n1-n2);
            //else if (op == '*')
            //    Console.WriteLine(n1*n2);
            //else
            //    Console.WriteLine(n1/n2);
            #endregion

            #region Question 13
            //Console.WriteLine("Enter Your string : ");
            //string s = Console.ReadLine();
            //string result = "";

            //for (int i = s.Length - 1; i >= 0; i--)
            //{
            //    result += s[i];
            //}
            //Console.WriteLine(result);
            #endregion

            #region Question 14
            //Console.Write("Enter Number: ");
            //int num = int.Parse(Console.ReadLine());
            //int result = 0;
            //while (num != 0)
            //{
            //    int s = num % 10;    
            //    result = result * 10 + s;
            //    num =num / 10;           
            //}
            //Console.WriteLine(result);
            #endregion

            #region Question 15
            //Console.Write("Enter First Number: ");
            //int start = int.Parse(Console.ReadLine());

            //Console.Write("Enter Last Number: ");
            //int end = int.Parse(Console.ReadLine());
            //for (int i = start; i <= end; i++)
            //{
            //    if (IsPrime(i))
            //    {
            //        Console.Write(i + " ");
            //    }
            //}
            #endregion

            #region Question 16
            //Console.Write("Enter Number: ");
            //int num = int.Parse(Console.ReadLine());
            //int y;
            //string result = "";
            //if (num == 0) 
            //    Console.WriteLine(num);
            //while (num > 0)
            //{
            //    y = num % 2;
            //    result = y + result; 
            //    num = num / 2;
            //}
            //Console.WriteLine(result);
            #endregion

            #region Question 17
            //Console.WriteLine("Enter First Point: ");
            //Console.Write("X1: ");
            //int x1 = int.Parse(Console.ReadLine());
            //Console.Write("Y1: ");
            //int y1 = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter Second Point: ");
            //Console.Write("X2: ");
            //int x2 = int.Parse(Console.ReadLine());
            //Console.Write("Y2: ");
            //int y2 = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter Third Point: ");
            //Console.Write("X3: ");
            //int x3 = int.Parse(Console.ReadLine());
            //Console.Write("Y1: ");
            //int y3 = int.Parse(Console.ReadLine());

            //int m1 = (y1 - y2) / (x1 - x2);
            //int m2 = (y2 - y3)/ (x2 - x3);

            //if (m1 == m2)
            //    Console.WriteLine("Yes");
            //else
            //    Console.WriteLine("No");
            #endregion

            #region Question 18
            //Console.WriteLine("Enter Time: ");
            //int t = int.Parse(Console.ReadLine());
            //if (t >= 2 && t < 3)
            //    Console.WriteLine("Highly Efficient");
            //else if (t >= 3 && t < 4)
            //    Console.WriteLine("increase speed");
            //else if (t >= 4 && t <= 5)
            //    Console.WriteLine("Must have training");
            //else
            //    Console.WriteLine("Leave the work");
            #endregion

            #region Question 19
            //Console.Write("Enter Size: ");
            //int size = int.Parse(Console.ReadLine());
            //for(int i = 0; i < size; i++) 
            //{
            //    for(int j =0;j<size;j++)
            //        if(i==j)
            //            Console.Write(1+ " ");
            //        else
            //            Console.Write(0+ " ");
            //    Console.WriteLine();
            //}
            #endregion

            #region Question 20
            //Console.Write("Enter Number of Array you want:");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //int sum = 0;
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter Number {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //    sum += arr[i];
            //    Console.WriteLine();
            //}
            //Console.WriteLine(sum);
            #endregion

            #region Question 21
            //Console.Write("Enter Size of Array :");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr1 = new int[size];
            //int[] arr2 = new int[size];
            //int[] result = new int[size*2];

            //Console.WriteLine("EnterNumbers of Array 1 :");
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter Number {i + 1}: ");
            //    arr1[i] = int.Parse(Console.ReadLine());
            //}

            //Console.WriteLine("EnterNumbers of Array 2 :");
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter Number {i + 1}: ");
            //    arr2[i] = int.Parse(Console.ReadLine());
            //}

            //for (int i = 0; i < size; i++)
            //{
            //    result[i] = arr1[i];
            //    result[i + size] = arr2[i];
            //}
            //Array.Sort(result);
            //for(int i =0;i<size*2;i++)
            //    Console.Write(result[i]+ " ");
            #endregion

            #region Question 22
            //Console.Write("Enter Size Array:");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //Dictionary<int, int> freq = new Dictionary<int, int>();
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter Number {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //    if (freq.ContainsKey(arr[i]))
            //        freq[arr[i]]+=1;
            //    else
            //        freq[arr[i]] = 1;
            //}
            //foreach (var element in freq)
            //{
            //    Console.WriteLine("Number: " + element.Key + ", Frequency: " + element.Value);
            //}
            #endregion

            #region Question 23
            //Console.Write("Enter Size Array:");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //int max = int.MinValue;
            //int min = int.MaxValue;
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter Number {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //    if(arr[i]>=max)
            //        max = arr[i];
            //    if (arr[i]<=min)
            //        min = arr[i];
            //}
            //    Console.WriteLine("Max : "+max + "  " +"Min : "+ min);
            #endregion

            #region Question 24
            //Console.Write("Enter Size Array:");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //int max1 = int.MinValue;
            //int max2 = int.MinValue;
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter Number {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //    if (arr[i] >= max1)
            //    {
            //        max2 = max1;
            //        max1 = arr[i];
            //    }
            //    else if (arr[i] > max2 && arr[i] != max1)
            //    {
            //        max2 = arr[i];
            //    }
            //}
            //Console.WriteLine("Max2 : " + max2 );
            #endregion

            #region Question 25
            //Console.Write("Enter Size Array:");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //int distance = 0;
            //Dictionary<int, int> position = new Dictionary<int, int>();
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter Number {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //    if (position.ContainsKey(arr[i]))
            //    {
            //        int x = i - position[arr[i]] - 1;
            //        if(x>distance)
            //            distance = x;
            //    }
            //    else
            //        position[arr[i]] = i;
            //}
            //Console.WriteLine(distance);
            #endregion

            #region Question 26
            //Console.Write("Enter your string: ");
            //string s = Console.ReadLine();
            //string[] x = s.Split(' ');
            //string result="";
            //for (int i = x.Length - 1; i >= 0; i--)
            //    result += x[i] + " ";
            //Console.Write(result);
            #endregion

            #region Question 27
            //Console.Write("Enter Size: ");
            //int size = int.Parse(Console.ReadLine());
            //int[,] arr = new int[size, size];
            //int[,] copy = new int[size, size];

            //for (int i = 0; i < size; i++)
            //{
            //    for (int j = 0; j < size; j++)
            //    {
            //        Console.Write($"Enter array{i + 1},{j + 1} value: ");
            //        arr[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}
            //copy = arr;
            //for (int i = 0; i < size; i++)
            //{
            //    for (int j = 0; j < size; j++)
            //    {
            //        Console.Write(arr[i, j] + " ");
            //    }
            //}
            #endregion

            #region Question 28
            //Console.Write("Enter size of Array:");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //int sum = 0;
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter Number {i + 1}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //    sum += arr[i];
            //    Console.WriteLine();
            //}
            //for (int i = size - 1; i >= 0; i--)
            //{
            //    Console.Write(arr[i] + " ");
            //}
            #endregion
        }
    }
}