using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

    public static partial class Extensions
    {
        #region Array & List
        /// <summary>
        /// Get array with unique ids of another array
        /// </summary>
        public static int[] GetUniqueRandomObjectIDs<T>(T[] array, int count)
        {
#if UNITY_EDITOR
            if (count >= array.Length)
            {
                Debug.LogError("Array is to small!");
            }

            if (count == 1) Debug.LogWarning("Don't use GetUniqueRandomObjectIDs if count is 1!");
#endif

            List<int> objectIDs = new List<int>();

            for (int i = 0; i < count; i++)
            {
                int randomValue = -1;

                do
                {
                    randomValue = Random.Range(0, array.Length);
                }
                while (objectIDs.FindIndex(x => x == randomValue) != -1);

                objectIDs.Add(randomValue);
            }

            return objectIDs.ToArray();
        }

        /// <summary>
        /// Get unique random objects
        /// </summary>
        public static T[] GetUniqueRandomObjects<T>(T[] array, int count)
        {
#if UNITY_EDITOR
            if (count >= array.Length)
            {
                Debug.LogError("Array is to small!");
            }

            if (count == 1)
                Debug.LogWarning("Don't use GetUniqueRandomObjects if count is 1!");
#endif

            List<int> objectIDs = new List<int>();
            List<T> resultList = new List<T>();

            for (int i = 0; i < count; i++)
            {
                int randomValue = -1;

                do
                {
                    randomValue = Random.Range(0, array.Length);
                }
                while (objectIDs.FindIndex(x => x == randomValue) != -1);

                objectIDs.Add(randomValue);

                resultList.Add(array[randomValue]);
            }

            return resultList.ToArray();
        }

        /// <summary>
        /// Get array with unique ids of another list
        /// </summary>
        public static int[] GetUniqueRandomObjectIDs<T>(List<int> array, int count)
        {
#if UNITY_EDITOR
            if (count >= array.Count)
            {
                Debug.LogError("Array is to small!");
            }

            if (count == 1)
                Debug.LogWarning("Don't use GetUniqueRandomObjectIDs if count is 1!");
#endif

            List<int> objectIDs = new List<int>();

            for (int i = 0; i < count; i++)
            {
                int randomValue = -1;

                do
                {
                    randomValue = Random.Range(0, array.Count);
                }
                while (objectIDs.FindIndex(x => x == randomValue) != -1);

                objectIDs.Add(randomValue);
            }

            return objectIDs.ToArray();
        }

        /// <summary>
        /// Get unique random objects
        /// </summary>
        public static T[] GetUniqueRandomObjects<T>(List<T> array, int count)
        {
#if UNITY_EDITOR
            if (count >= array.Count)
            {
                Debug.LogError("Array is to small!");
            }

            if (count == 1)
                Debug.LogWarning("Don't use GetUniqueRandomObjects if count is 1!");
#endif

            List<int> objectIDs = new List<int>();
            List<T> resultList = new List<T>();

            for (int i = 0; i < count; i++)
            {
                int randomValue = -1;

                do
                {
                    randomValue = Random.Range(0, array.Count);
                }
                while (objectIDs.FindIndex(x => x == randomValue) != -1);

                objectIDs.Add(randomValue);

                resultList.Add(array[randomValue]);
            }

            return resultList.ToArray();
        }

        /// <summary>
        /// Check if index is inside array range
        /// </summary>
        public static bool IsInRange<T>(this T[] array, int value)
        {
            return (value >= 0 && value < array.Length);
        }

        /// <summary>
        /// Check if index is inside list range
        /// </summary>
        public static bool IsInRange<T>(this List<T> list, int value)
        {
            return (value >= 0 && value < list.Count);
        }

        /// <summary>
        /// Check if array is null or empty
        /// </summary>
        public static bool IsNullOrEmpty<T>(this T[] array)
        {
            return (array == null || array.Length == 0);
        }

        public static K[] Convert<T, K>(this T[] array, Func<T, K> converter)
        {
            var result = new K[array.Length];

            for(int i = 0; i <  array.Length; i++)
            {
                result[i] = converter(array[i]);
            }

            return result;
        }

        public static int Sum<T>(this T[] array, Func<T, int> sumFun)
        {
            int sum = 0;

            for(int i = 0; i < array.Length; i++)
            {
                sum += sumFun(array[i]);
            }

            return sum;
        }

        public static float Sum<T>(this T[] array, Func<T, float> sumFun)
        {
            float sum = 0;

            for (int i = 0; i < array.Length; i++)
            {
                sum += sumFun(array[i]);
            }

            return sum;
        }

        public static int Sum<T>(this List<T> list, Func<T, int> sumFun)
        {
            int sum = 0;

            for (int i = 0; i < list.Count; i++)
            {
                sum += sumFun(list[i]);
            }

            return sum;
        }

        public static float Sum<T>(this List<T> list, Func<T, float> sumFun)
        {
            float sum = 0;

            for (int i = 0; i < list.Count; i++)
            {
                sum += sumFun(list[i]);
            }

            return sum;
        }

        public static bool Has<T>(this T[] array, Func<T, bool> searchFun)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (searchFun(array[i])) return true;
            }

            return false;
        }

        public static bool Has<T>(this List<T> list, Func<T, bool> searchFun)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (searchFun(list[i])) return true;
            }

            return false;
        }

        public static List<T> MakeCopy<T>(this List<T> list)
        {
            var copy = new List<T>();
            for(int i = 0; i < list.Count; i++)
            {
                copy.Add(list[i]);
            }
            return copy;
        }

        public static T[] DropLast<T>(this T[] array, int count)
        {
            if (count >= array.Length) return new T[0];

            T[] result = new T[array.Length - count];

            for (int i = 0; i < result.Length; i++) {
                result[i] = array[i];
            }

            return result;
        }

        public static T[] Sort<T, K>(this T[] array, Func<T, K> sortFun) where K: IComparable
        {
            var result = new T[array.Length];

            Array.Copy(array, result, array.Length);

            Array.Sort(result, (t1, t2) => sortFun(t1).CompareTo(sortFun(t2)));

            return result;
        }

        public static T[] SortRevese<T, K>(this T[] array, Func<T, K> sortFun) where K : IComparable
        {
            var result = new T[array.Length];

            Array.Copy(array, result, array.Length);

            Array.Sort(result, (t1, t2) => -sortFun(t1).CompareTo(sortFun(t2)));

            return result;
        }

        public static List<T> Remove<T>(this T[] array, T itemToRemove)
        {
            var result = new List<T>();

            for(int i = 0; i < array.Length; i++)
            {
                if(!array[i].Equals(itemToRemove))
                {
                    result.Add(array[i]);
                }
            }

            return result;
        }

        public static void ForEach<T>(this T[] array, System.Action<T> action)
        {
            for(int i = 0; i < array.Length; i++)
            {
                action(array[i]);
            }
        }

        public static T Find<T>(this T[] array, Func<T, bool> action)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if(action(array[i])) return array[i];
            }

            return default(T);
        }

        public static int IndexOf<T>(this T[] array, T t)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i].Equals(t)) return i;
            }

            return -1;
        }

        /// <summary>
        /// Check if list is null or empty
        /// </summary>
        public static bool IsNullOrEmpty<T>(this List<T> list)
        {
            return (list == null || list.Count == 0);
        }

        /// <summary>
        /// Display array to debug console
        /// </summary>
        public static void Display<T>(this T[] array, Func<T, string> function)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Debug.Log(function(array[i]));
            }
        }

        /// <summary>
        /// Display list to debug console
        /// </summary>
        public static void Display<T>(this List<T> array, Func<T, string> function)
        {
            for (int i = 0; i < array.Count; i++)
            {
                Debug.Log(function(array[i]));
            }
        }

        /// <summary>
        /// Get random item from array
        /// </summary>
        public static T GetRandomItem<T>(this T[] array)
        {
            return array[Random.Range(0, array.Length)];
        }

        /// <summary>
        /// Get random item from list
        /// </summary>
        public static T GetRandomItem<T>(this List<T> list)
        {
            return list[Random.Range(0, list.Count)];
        }

        /// <summary>
        /// Get item from array by index or random value if index higher than array size
        /// </summary>
        public static T GetByIndexOrRandom<T>(this T[] array, int index)
        {
            if (array.IsInRange(index))
            {
                return array[index];
            }

            return array.GetRandomItem();
        }

        /// <summary>
        /// Get item from list by index or random value if index higher than list size
        /// </summary>
        public static T GetByIndexOrRandom<T>(this List<T> list, int index)
        {
            if (list.IsInRange(index))
            {
                return list[index];
            }

            return list.GetRandomItem();
        }

        /// <summary>
        /// Randomize array elements
        /// </summary>
        public static void Shuffle<T>(this T[] array)
        {
            int n = array.Length;
            int k;
            T temp;

            while (n > 1)
            {
                k = Random.Range(0, n--);
                temp = array[n];
                array[n] = array[k];
                array[k] = temp;
            }
        }

        /// <summary>
        /// Randomize list elements
        /// </summary>
        public static void Shuffle<T>(this List<T> list)
        {
            int n = list.Count;
            int k;
            T temp;

            while (n > 1)
            {
                k = Random.Range(0, n--);
                temp = list[n];
                list[n] = list[k];
                list[k] = temp;
            }
        }

        public static T FindRandomOrder<T>(this List<T> list, Func<T, bool> action) 
        {
            var tabsIndices = new List<int>(list.Count);
            for (int i = 0; i < list.Count; i++) tabsIndices.Add(i);

            while (tabsIndices.Count > 0)
            {
                var i = Random.Range(0, tabsIndices.Count);

                var index = tabsIndices[i];
                tabsIndices.RemoveAt(i);

                if (action(list[index]))
                {
                    return list[index];
                }
            }

            return default(T);
        }

        public static T FindRandomOrder<T>(this T[] array, Func<T, bool> action)
        {
            var tabsIndices = new List<int>(array.Length);
            for (int i = 0; i < array.Length; i++) tabsIndices.Add(i);

            while (tabsIndices.Count > 0)
            {
                var i = Random.Range(0, tabsIndices.Count);

                var index = tabsIndices[i];
                tabsIndices.RemoveAt(i);

                if (action(array[index]))
                {
                    return array[index];
                }
            }

            return default(T);
        }

        /// <summary>
        /// Check if arrays are equal
        /// </summary>
        public static bool ArraysEqual<T>(this T[] a1, T[] a2)
        {
            if (ReferenceEquals(a1, a2))
                return true;

            if (a1 == null || a2 == null)
                return false;

            if (a1.Length != a2.Length)
                return false;

            EqualityComparer<T> comparer = EqualityComparer<T>.Default;
            for (int i = 0; i < a1.Length; i++)
            {
                if (!comparer.Equals(a1[i], a2[i]))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Check if lists are equal
        /// </summary>
        public static bool ArraysEqual<T>(this List<T> a1, List<T> a2)
        {
            if (ReferenceEquals(a1, a2))
                return true;

            if (a1 == null || a2 == null)
                return false;

            if (a1.Count != a2.Count)
                return false;

            EqualityComparer<T> comparer = EqualityComparer<T>.Default;
            for (int i = 0; i < a1.Count; i++)
            {
                if (!comparer.Equals(a1[i], a2[i]))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Crop array to length
        /// </summary>
        public static T[] SubArray<T>(this T[] data, int index, int length)
        {
            T[] result = new T[length];
            Array.Copy(data, index, result, 0, length);
            return result;
        }

        /// <summary>
        /// Check if index is last
        /// </summary>
        public static bool IsLast<T>(this T[] array, int index)
        {
            return array.Length - 1 == index;
        }

        /// <summary>
        /// Check if index is last
        /// </summary>
        public static bool IsLast<T>(this List<T> list, int index)
        {
            return list.Count - 1 == index;
        }

        public static List<T> Filter<T>(this T[] array, Func<T, bool> func)
        {
            var resultList = new List<T>();

            for(int i = 0; i < array.Length; i++)
            {
                if (func(array[i])) resultList.Add(array[i]);
            }

            return resultList;
        }

        public static T Last<T>(this List<T> list)
        {
            return list[^1];
        }

        public static T Last<T>(this T[] array)
        {
            return array[^1];
        }
        #endregion
        
        #region Dictionary
        /// <summary>
        /// Add element to dictionary or add some new values if it exists
        /// </summary>
        public static int AddOrAdjust<T>(this Dictionary<T, int> dictionary, T key, int value)
        {
            if (dictionary.ContainsKey(key))
                dictionary[key] += value;
            else
                dictionary.Add(key, value);

            return dictionary[key];
        }

        /// <summary>
        /// Add element to dictionary or set some new values if it exists
        /// </summary>
        public static int AddOrSet<T>(this Dictionary<T, int> dictionary, T key, int value)
        {
            if (dictionary.ContainsKey(key))
                dictionary[key] = value;
            else
                dictionary.Add(key, value);

            return dictionary[key];
        }

        public static void ForEachKey<T,K>(this Dictionary<T, K> dictionary, System.Action<T> action)
        {
            foreach(var key in dictionary.Keys)
            {
                action(key);
            }
        }

        public static void ForEachValue<T, K>(this Dictionary<T, K> dictionary, System.Action<K> action)
        {
            foreach (var value in dictionary.Values)
            {
                action(value);
            }
        }

        #endregion
    }