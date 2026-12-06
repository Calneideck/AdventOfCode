using System;
using System.IO;
using System.Linq;

namespace AdventOfCode
{
    class Day3 : Day
    {
        string[] lines = File.ReadAllLines("Input/3.txt");

        public override object Part1()
        {
            ulong count = 0;
            var map = lines.GetMap();

            for (int x = 0; x < lines[1].Length - 1; x++)
                for (int y = 0; y < lines.Length; y++)
                    if (map[new V2(x, y)] == '#')
                    {
                        int maxLen = Math.Min(lines.Length - 1 - x, lines.Length - 1 - y);
                        for (int len = 1; len <= maxLen; len++)
                        {
                            if (map[new V2(x + len, y)] == '.') continue;
                            if (map[new V2(x, y + len)] == '.') continue;
                            if (map[new V2(x + len, y + len)] == '.') continue;

                            count++;
                        }
                    }

            return count;
        }

        public override object Part2()
        {
            ulong count = 0;
            var map = lines.GetMap();

            for (int x = 0; x < lines[1].Length - 1; x++)
                for (int y = 0; y < lines.Length; y++)
                {
                    V2 p = new(x, y);
                    if (map[p] == '#')
                    {
                        int maxLen = Math.Min(lines.Length - 1 - x, lines.Length - 1 - y);
                        for (int len = 1; len <= maxLen; len++)
                        {
                            if (map[new V2(x + len, y)] == '.') continue;
                            if (map[new V2(x, y + len)] == '.') continue;
                            if (map[new V2(x + len, y + len)] == '.') continue;

                            count++;
                        }

                        // Diagonals
                        var next = map.Where(kv => kv.Key.x > x && kv.Key.y > y && kv.Value == '#').Select(kv => kv.Key);
                        foreach (V2 c in next)
                        {
                            V2 dir = c - p;
                            if (!map.TryGetValue(new V2(x - dir.y, y + dir.x), out char c1) || c1 == '.')
                                continue;
                            if (!map.TryGetValue(new V2(c.x - dir.y, c.y + dir.x), out char c2) || c2 == '.')
                                continue;

                            count++;
                        }
                    }
                }

            return count;
        }
    }
}
