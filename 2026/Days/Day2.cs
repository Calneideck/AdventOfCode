using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace AdventOfCode
{
    class Day2 : Day
    {
        string line = File.ReadAllText("Input/2.txt");
        char[] map = ['r', 'o', 'y', 'g', 'b', 'v'];

        public override object Part1()
        {
            int pos = 0;
            long count = 0;

            for (int i = 0; i < line.Length; i++)
            {
                int next = Array.IndexOf(map, line[i]);
                int amount = (next - pos + 6) % 6;
                if (amount == 0) amount = 6;
                count += amount;
                pos = next;
            }

            return count;
        }

        public override object Part2()
        {
            long count = 0;

            Dictionary<char, int> nums = new()
            {
                { 'r', 0 },
                { 'o', 0 },
                { 'y', 0 },
                { 'g', 0 },
                { 'b', 0 },
                { 'v', 0 },
            };

            for (int i = 0; i < line.Length; i++)
                nums[line[i]]++;

            int pos = 0;
            while (nums.Any(kv => kv.Value > 0))
            {
                char c = map[pos];
                var nextKv = nums.Where(n => n.Value > 0).MaxBy(a =>
                {
                    int next = Array.IndexOf(map, a.Key);
                    int amount = (next - pos + 6) % 6;
                    if (amount == 0) amount = 6;
                    return amount;
                });

                int next = Array.IndexOf(map, nextKv.Key);
                int amount = (next - pos + 6) % 6;
                if (amount == 0) amount = 6;
                count += amount;
                pos = next;

                nums[nextKv.Key]--;
            }

            return count;
        }
    }
}
