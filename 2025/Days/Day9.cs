using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode
{
    class Day9 : Day
    {
        string[] lines = File.ReadAllLines("Input/9.txt");
        List<V2> points = new();

        public override object Part1()
        {
            foreach (string line in lines)
            {
                int[] nums = line.GrabInts();
                points.Add(new V2(nums[0], nums[1]));
            }

            long largest = 0;

            for (int i = 0; i < points.Count - 1; i++)
                for (int j = i + 1; j < points.Count; j++)
                {
                    long w = Math.Abs(points[i].x - points[j].x) + 1;
                    long h = Math.Abs(points[i].y - points[j].y) + 1;
                    largest = Math.Max(largest, w * h);
                }

            return largest;
        }

        public override object Part2()
        {
            long largest = 0;

            for (int i = 0; i < points.Count - 1; i++)
                for (int j = i + 1; j < points.Count; j++)
                {
                    V2 pt3 = new V2(points[i].x, points[j].y);
                    V2 pt4 = new V2(points[j].x, points[i].y);

                    if (IsPointInPolygon(pt3) && IsPointInPolygon(pt4))
                    {
                        long w = Math.Abs(points[i].x - points[j].x) + 1;
                        long h = Math.Abs(points[i].y - points[j].y) + 1;
                        largest = Math.Max(largest, w * h);
                    }
                }

            return largest;
        }


        public bool IsPointInPolygon(V2 point)
        {
            // Edge check
            for (int i = 0, j = points.Count - 1; i < points.Count; j = i++)
                if (IsPointOnSegment(point, points[j], points[i]))
                    return true;

            // Ray-casting for inside
            bool inside = false;
            int k = points.Count - 1;

            for (int i = 0; i < points.Count; i++)
            {
                var pi = points[i];
                var pj = points[k];

                bool intersect = ((pi.y > point.y) != (pj.y > point.y)) &&
                    (point.x < (long)(pj.x - pi.x) * (point.y - pi.y) / (pj.y - pi.y) + pi.x);

                if (intersect)
                    inside = !inside;

                k = i;
            }

            return inside;
        }

        private static bool IsPointOnSegment(V2 p, V2 a, V2 b)
        {
            // Cross product must be 0
            int cross =
                (p.y - a.y) * (b.x - a.x) -
                (p.x - a.x) * (b.y - a.y);

            if (cross != 0)
                return false;

            // Check within bounding box
            return p.x >= Math.Min(a.x, b.x) && p.x <= Math.Max(a.x, b.x) &&
                   p.y >= Math.Min(a.y, b.y) && p.y <= Math.Max(a.y, b.y);
        }
    }
}
