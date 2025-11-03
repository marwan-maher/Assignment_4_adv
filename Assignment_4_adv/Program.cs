using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4_adv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  1
            //    int[] arr = { 1, 2, 2, 3, 3, 3 };
            //    Hashtable freq = new Hashtable();

            //    foreach (int n in arr)
            //    {
            //        if (freq.ContainsKey(n))
            //            freq[n] = (int)freq[n] + 1;
            //        else
            //            freq[n] = 1;
            //    }

            //    foreach (DictionaryEntry e in freq)
            //        Console.WriteLine($"{e.Key} => {e.Value}");
            #endregion
            #region 2
            //    int maxValue = int.MinValue;
            //    object maxKey = null;

            //    foreach (DictionaryEntry e in freq)
            //    {
            //        if ((int)e.Value > maxValue)
            //        {
            //            maxValue = (int)e.Value;
            //            maxKey = e.Key;
            //        }
            //    }

            //    Console.WriteLine($"Key with highest value: {maxKey}");
            #endregion
            #region 3
            //    Hashtable table = new Hashtable() {
            //    {"key1", "apple"},
            //    {"key2", "banana"},
            //    {"key3", "apple"}
            //};

            //    string target = "apple";
            //    bool found = false;

            //    foreach (DictionaryEntry e in table)
            //    {
            //        if (e.Value.Equals(target))
            //        {
            //            Console.WriteLine(e.Key);
            //            found = true;
            //        }
            //    }

            //    if (!found)
            //        Console.WriteLine("Key not found");
            #endregion
            #region 4
            //    string[] words = { "eat", "tea", "tan", "ate", "nat", "bat" };
            //    var groups = new Dictionary<string, List<string>>();

            //    foreach (string w in words)
            //    {
            //        string key = new string(w.OrderBy(c => c).ToArray());
            //        if (!groups.ContainsKey(key))
            //            groups[key] = new List<string>();
            //        groups[key].Add(w);
            //    }

            //    foreach (var g in groups.Values)
            //        Console.WriteLine(string.Join(", ", g));
            #endregion
            #region 5
            //int[] arr = { 1, 2, 3, 2 };
            //HashSet<int> seen = new HashSet<int>();
            //bool hasDup = false;

            //foreach (int n in arr)
            //{
            //    if (!seen.Add(n))
            //    {
            //        hasDup = true;
            //        break;
            //    }
            //}

            //Console.WriteLine(hasDup ? "Duplicates found" : "No duplicates");
            #endregion
            #region 6 

            //SortedDictionary<int, string> students = new SortedDictionary<int, string>();
            //students.Add(101, "Ali");
            //students.Add(103, "Mona");
            //students.Add(102, "Sara");

            //students.Remove(103);
            //Console.WriteLine(students[101]); // Retrieve

            //foreach (var s in students)
            //    Console.WriteLine($"{s.Key} - {s.Value}");

            #endregion
            #region 7

            //SortedList employees = new SortedList();
            //employees.Add(1001, "Ahmed");
            //employees.Add(1003, "Heba");
            //employees.Add(1002, "Omar");

            //foreach (DictionaryEntry e in employees)
            //    Console.WriteLine($"{e.Key} => {e.Value}");
            #endregion
            #region 8

            //int[] arr = { 1, 2, 4, 6 };
            //int N = 6;

            //HashSet<int> set = new HashSet<int>(arr);
            //for (int i = 1; i <= N; i++)
            //{
            //    if (!set.Contains(i))
            //        Console.WriteLine(i);
            //}
            #endregion
            #region 9

            //List<int> nums = new List<int> { 1, 2, 2, 3, 3 };
            //HashSet<int> unique = new HashSet<int>(nums);
            //foreach (int n in unique)
            //    Console.WriteLine(n);

            #endregion
            #region 10

            //    Hashtable table = new Hashtable() {
            //    {"A", 1},
            //    {"B", 2},
            //    {"C", 3}
            //};

            //    Hashtable swapped = new Hashtable();
            //    foreach (DictionaryEntry e in table)
            //        swapped[e.Value] = e.Key;

            //    foreach (DictionaryEntry e in swapped)
            //        Console.WriteLine($"{e.Key} => {e.Value}");

            #endregion
            #region 11

            //HashSet<int> A = new HashSet<int> { 1, 2, 3 };
            //HashSet<int> B = new HashSet<int> { 3, 4, 5 };

            //A.UnionWith(B);
            //foreach (int x in A)
            //    Console.WriteLine(x);

            #endregion
            #region 12

            //    Dictionary<string, int> dict = new Dictionary<string, int> {
            //    {"apple",1},
            //    {"animal",2},
            //    {"airport",3}
            //};

            //    char target = 'a';
            //    int count = 0;

            //    foreach (var k in dict.Keys)
            //        if (k.StartsWith(target))
            //            count++;

            //    Console.WriteLine(count);

            #endregion
            #region 13

            //SortedSet<int> set = new SortedSet<int> { 1, 3, 5, 7, 9 };
            //int target = 4;

            //List<int> greater = new List<int>();
            //foreach (int n in set)
            //    if (n > target)
            //        greater.Add(n);

            //Console.WriteLine(string.Join(", ", greater));

            #endregion
        }
    }
}
