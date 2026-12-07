using System;
using System.Collections.Generic;

class BellmanFord
{
    static int[] Run(int n, List<int[]> edges, int start)
    {
        int[] dist = new int[n];
        for (int i = 0; i < n; i++)
        {
            dist[i] = int.MaxValue;
        }
        dist[start] = 0;

        for (int round = 0; round < n - 1; round++)
        {
            bool changed = false;
            foreach (int[] e in edges)
            {
                int from = e[0], to = e[1], w = e[2];
                if (dist[from] != int.MaxValue && dist[from] + w < dist[to])
                {
                    dist[to] = dist[from] + w;
                    changed = true;
                }
            }
            if (!changed)
            {
                break;
            }
        }

        foreach (int[] e in edges)
        {
            if (dist[e[0]] != int.MaxValue && dist[e[0]] + e[2] < dist[e[1]])
            {
                return null;
            }
        }
        return dist;
    }

    static void Print(int n, List<int[]> edges, int start)
    {
        int[] dist = Run(n, edges, start);
        if (dist == null)
        {
            Console.WriteLine("Есть цикл с отрицательным весом, кратчайших путей нет");
            return;
        }
        for (int i = 0; i < n; i++)
        {
            string text = dist[i] == int.MaxValue ? "недостижима" : dist[i].ToString();
            Console.WriteLine((char)('A' + start) + " -> " + (char)('A' + i) + " : " + text);
        }
    }

    static void Main()
    {
        List<int[]> edges = new List<int[]>
        {
            new int[] {0, 1, 6},    // A -> B  6
            new int[] {0, 2, 7},    // A -> C  7
            new int[] {1, 2, 8},    // B -> C  8
            new int[] {1, 3, 5},    // B -> D  5
            new int[] {1, 4, -4},   // B -> E  -4  (отрицательный вес)
            new int[] {2, 3, -3},   // C -> D  -3  (отрицательный вес)
            new int[] {2, 4, 9},    // C -> E  9
            new int[] {3, 1, -2},   // D -> B  -2  (отрицательный вес)
            new int[] {4, 3, 7}     // E -> D  7
        };
        Print(5, edges, 0);

        Console.WriteLine();

        List<int[]> withCycle = new List<int[]>
        {
            new int[] {0, 1, 1},    // A -> B  1
            new int[] {1, 2, -3},   // B -> C  -3
            new int[] {2, 1, 1}     // C -> B  1
        };
        Print(3, withCycle, 0);
    }
}
