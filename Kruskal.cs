using System;
using System.Collections.Generic;

class Kruskal
{
    static int Find(int[] parent, int v)
    {
        while (parent[v] != v)
        {
            parent[v] = parent[parent[v]];
            v = parent[v];
        }
        return v;
    }

    static int KruskalMst(int n, List<int[]> edges)
    {
        edges.Sort((a, b) => a[0].CompareTo(b[0]));

        int[] parent = new int[n];
        for (int i = 0; i < n; i++)
        {
            parent[i] = i;
        }

        int total = 0;
        int count = 0;

        foreach (int[] e in edges)
        {
            int a = Find(parent, e[1]);
            int b = Find(parent, e[2]);

            if (a != b)
            {
                parent[a] = b;
                total += e[0];
                count++;
                Console.WriteLine((char)('A' + e[1]) + " - " + (char)('A' + e[2]) + " : " + e[0]);
            }
        }

        if (count != n - 1)
        {
            Console.WriteLine("Граф несвязный, дерево построить нельзя");
            return -1;
        }
        return total;
    }

    static void Main()
    {

        List<int[]> edges = new List<int[]>
        {
            new int[] {2, 0, 1},   // A - B
            new int[] {6, 0, 3},   // A - D
            new int[] {3, 1, 2},   // B - C
            new int[] {8, 1, 3},   // B - D
            new int[] {5, 1, 4},   // B - E
            new int[] {7, 2, 4},   // C - E
            new int[] {9, 3, 4}    // D - E
        };

        Console.WriteLine("Рёбра минимального остовного дерева:");
        int total = KruskalMst(5, edges);
        Console.WriteLine("Общий вес: " + total);
    }
}
