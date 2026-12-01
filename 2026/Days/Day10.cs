using System.Collections.Generic;
using System.Linq;
using System.IO;
using System;

namespace AdventOfCode
{
    class Day10 : Day
    {
        string[] lines = File.ReadAllLines("Input/10.txt");

        public override object Part1()
        {
            long count = 0;

            foreach (string line in lines)
            {
                var a = line.Split(' ');

                bool[] target = a[0][1..^1].Select(c => c == '#').ToArray();
                List<int[]> buttons = new();
                foreach (string b in a[1..^1])
                    buttons.Add(b.GrabInts());

                count += Solve(target, buttons);
            }

            return count;
        }

        public override object Part2()
        {
            long count = 0;

            foreach (string line in lines)
            {
                var a = line.Split(' ');

                int[] target = a[^1].GrabInts();
                List<int[]> buttons = new();
                foreach (string b in a[1..^1])
                    buttons.Add(b.GrabInts());

                List<int[]> newButtons = new();

                for (int i = 0; i < buttons.Count; i++)
                {
                    bool good = true;

                    for (int j = 0; j < buttons.Count; j++)
                    {
                        if (i == j) continue;

                        if (buttons[i].All(index => buttons[j].Contains(index)))
                        {
                            good = false;
                            break;
                        }
                    }

                    if (good)
                        newButtons.Add(buttons[i]);
                }

                count += SolvePart2(target, newButtons);
            }

            return count;
        }

        int currentMin;
        int bail = 10;

        int Solve(bool[] target, List<int[]> buttons)
        {
            currentMin = int.MaxValue;

            bool[] current = new bool[target.Length];
            for (int i = 0; i < buttons.Count; i++)
                DoSolve(target, buttons, current, i, 0);

            return currentMin;
        }

        void DoSolve(bool[] target, List<int[]> buttons, bool[] current, int index, int count)
        {
            if (++count >= currentMin || count > bail)
                return;

            current = [.. current];
            foreach (var i in buttons[index])
                current[i] = !current[i];

            bool good = true;
            for (int i = 0; i < target.Length; i++)
                if (target[i] != current[i])
                {
                    good = false;
                    break;
                }

            if (good)
            {
                currentMin = count;
                return;
            }

            for (int i = 0; i < buttons.Count; i++)
                if (i != index)
                    DoSolve(target, buttons, current, i, count);
        }

        int SolvePart2(int[] target, List<int[]> buttons)
        {
            currentMin = int.MaxValue;
            bail = 100;

            int[] current = new int[target.Length];
            for (int i = 0; i < buttons.Count; i++)
                DoSolvePart2(target, buttons, current, i, 0);

            return currentMin;
        }

        void DoSolvePart2(int[] target, List<int[]> buttons, int[] current, int index, int count)
        {
            if (++count >= currentMin)
                return;

            if (count > bail) return;

            current = [.. current];
            foreach (var val in buttons[index])
                current[val]++;

            bool good = true;
            for (int i = 0; i < target.Length; i++)
                if (current[i] < target[i])
                {
                    good = false;
                    break;
                }

            if (good)
            {
                currentMin = count;
                return;
            }

            for (int i = 0; i < buttons.Count; i++)
            {
                bool keepGoing = false;
                foreach (var nextIndex in buttons[i])
                    if (current[nextIndex] < target[nextIndex])
                    {
                        keepGoing = true;
                        break;
                    }

                if (keepGoing)
                    DoSolvePart2(target, buttons, current, i, count);
            }
        }
    }
}
