using System;
using System.Collections;

namespace Adv02
{
    class Program
    {
        static void Main(string[] args)
        {
            Q1();
            Q2();
            Q3();
            Q4();
            Q5();
            Q6();
            Q7();
            Q8();
            Q9();
            Q10();
            Q11();
            Q12();
            Q13();
        }

        #region Q1
        static void Q1()
        {
            int[] arr = { 5, 1, 4, 2, 8 };
            bool swapped;
            for (int i = 0; i < arr.Length - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
            Console.WriteLine("Q1: " + string.Join(", ", arr));
        }
        #endregion

        #region Q2
        static void Q2()
        {
            ArrayList list = new ArrayList() { 1, 2, 3, 4, 5 };
            int left = 0, right = list.Count - 1;
            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;
                left++; right--;
            }
            Console.WriteLine("Q2: " + string.Join(", ", list.ToArray()));
        }
        #endregion

        #region Q3
        static void Q3()
        {
            int[] arr = { 11, 5, 3 };
            int[] queries = { 1, 5, 13 };
            foreach (int x in queries)
            {
                int count = 0;
                foreach (int n in arr)
                    if (n > x) count++;
                Console.WriteLine($"Q3 ({x}): {count}");
            }
        }
        #endregion

        #region Q4
        static void Q4()
        {
            int[] arr = { 1, 3, 2, 3, 1 };
            bool pal = true;
            for (int i = 0; i < arr.Length / 2; i++)
                if (arr[i] != arr[arr.Length - 1 - i]) pal = false;
            Console.WriteLine("Q4: " + (pal ? "YES" : "NO"));
        }
        #endregion

        #region Q5
        static void Q5()
        {
            Queue q = new Queue();
            q.Enqueue(1); q.Enqueue(2); q.Enqueue(3); q.Enqueue(4);
            Stack s = new Stack();
            while (q.Count > 0) s.Push(q.Dequeue());
            while (s.Count > 0) q.Enqueue(s.Pop());
            Console.WriteLine("Q5: " + string.Join(", ", q.ToArray()));
        }
        #endregion

        #region Q6
        static void Q6()
        {
            string str = "((()))";
            Stack s = new Stack();
            bool balanced = true;
            foreach (char c in str)
            {
                if (c == '(') s.Push(c);
                else if (c == ')')
                {
                    if (s.Count == 0) { balanced = false; break; }
                    s.Pop();
                }
            }
            if (s.Count != 0) balanced = false;
            Console.WriteLine("Q6: " + (balanced ? "Balanced" : "Not Balanced"));
        }
        #endregion

        #region Q7
        static void Q7()
        {
            int[] arr = { 1, 2, 2, 3, 4, 4, 5 };
            ArrayList list = new ArrayList();
            foreach (int n in arr)
                if (!list.Contains(n)) list.Add(n);
            Console.WriteLine("Q7: " + string.Join(", ", list.ToArray()));
        }
        #endregion

        #region Q8
        static void Q8()
        {
            ArrayList list = new ArrayList() { 1, 2, 3, 4, 5, 6 };
            for (int i = list.Count - 1; i >= 0; i--)
                if (Convert.ToInt32(list[i]) % 2 != 0)
                    list.RemoveAt(i);
            Console.WriteLine("Q8: " + string.Join(", ", list.ToArray()));
        }
        #endregion

        #region Q9
        static void Q9()
        {
            Queue q = new Queue();
            q.Enqueue(1);
            q.Enqueue("Apple");
            q.Enqueue(5.28);
            Console.Write("Q9: ");
            foreach (var i in q) Console.Write(i + " ");
            Console.WriteLine();
        }
        #endregion

        #region Q10
        static void Q10()
        {
            Stack s = new Stack();
            for (int i = 1; i <= 10; i++) s.Push(i);
            int target = 5, count = 0; bool found = false;
            foreach (int n in s)
            {
                count++;
                if (n == target)
                {
                    Console.WriteLine($"Q10: Found (count={count})");
                    found = true; break;
                }
            }
            if (!found) Console.WriteLine("Q10: Not Found");
        }
        #endregion

        #region Q11
        static void Q11()
        {
            int[] a1 = { 1, 2, 3, 4, 4 };
            int[] a2 = { 10, 4, 4 };
            ArrayList result = new ArrayList(a1.Length);
            ArrayList temp = new ArrayList(a2);
            foreach (int n in a1)
                if (temp.Contains(n))
                {
                    result.Add(n);
                    temp.Remove(n);
                }
            Console.WriteLine("Q11: " + string.Join(", ", result.ToArray()));
        }
        #endregion

        #region Q12
        static void Q12()
        {
            int[] arr = { 1, 2, 3, 7, 5 };
            int target = 12;
            for (int i = 0; i < arr.Length; i++)
            {
                int sum = 0;
                for (int j = i; j < arr.Length; j++)
                {
                    sum += arr[j];
                    if (sum == target)
                    {
                        Console.Write("Q12: ");
                        for (int k = i; k <= j; k++) Console.Write(arr[k] + " ");
                        Console.WriteLine();
                        return;
                    }
                }
            }
            Console.WriteLine("Q12: No sublist found");
        }
        #endregion

        #region Q13
        static void Q13()
        {
            Queue q = new Queue();
            q.Enqueue(1); q.Enqueue(2); q.Enqueue(3); q.Enqueue(4); q.Enqueue(5);
            int k = 3;
            Stack s = new Stack();
            for (int i = 0; i < k; i++) s.Push(q.Dequeue());
            while (s.Count > 0) q.Enqueue(s.Pop());
            int rem = q.Count - k;
            for (int i = 0; i < rem; i++) q.Enqueue(q.Dequeue());
            Console.WriteLine("Q13: " + string.Join(", ", q.ToArray()));
        }
        #endregion
    }
}