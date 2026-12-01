using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode
{
    class Day1 : Day
    {
        string[] lines = File.ReadAllLines("Input/1.txt");

        public override object Part1()
        {
            Dictionary<int, int> nums = [];

            foreach (string line in lines)
            {
                int a = int.Parse(line);
                if (nums.TryGetValue(a, out int value))
                    nums[a] = ++value;
                else
                    nums.Add(a, 1);
            }

            var sorted = nums.ToList();
            sorted.Sort((kv1, kv2) => kv2.Value - kv1.Value);

            return sorted[0].Key * sorted[1].Key * sorted[2].Key;
        }

        public override object Part2()
        {
            Dictionary<int, int> nums = [];

            foreach (string line in lines)
            {
                int a = int.Parse(line);
                if (nums.TryGetValue(a, out int value))
                    nums[a] = ++value;
                else
                    nums.Add(a, 1);
            }

            var sorted = nums.ToList();
            sorted.Sort((kv1, kv2) => kv1.Value - kv2.Value);

            return sorted[0].Key * sorted[1].Key * sorted[2].Key;
        }
    }
}
