using System;

class Prim
{
    static int PrimMst(int[,] g)
    {
        int n = g.GetLength(0);
        bool[] inTree = new bool[n];
        int[] minEdge = new int[n]; // самое дешёвое ребро от дерева до вершины
        int[] parent = new int[n];

        for (int i = 0; i < n; i++)
        {
            minEdge[i] = int.MaxValue;
            parent[i] = -1;
        }
        minEdge[0] = 0;

        int total = 0;

        for (int step = 0; step < n; step++)
        {
            // Среди вершин вне дерева ищем ту, до которой ребро дешевле всего
            int v = -1;
            for (int i = 0; i < n; i++)
            {
                if (!inTree[i] && (v == -1 || minEdge[i] < minEdge[v]))
                {
                    v = i;
                }
            }

            if (minEdge[v] == int.MaxValue) //до оставшихся вершин не дотянуться
            {
                Console.WriteLine("Граф несвязный, дерево построить нельзя");
                return -1;
            }

            // 2) Добавляем её в дерево
            inTree[v] = true;
            total += minEdge[v];
            if (parent[v] != -1)
            {
                Console.WriteLine((char)('A' + parent[v]) + " - " + (char)('A' + v) + " : " + minEdge[v]);
            }

            // Новая вершина могла дать более дешёвые рёбра к остальным
            for (int u = 0; u < n; u++)
            {
                if (g[v, u] != 0 && !inTree[u] && g[v, u] < minEdge[u])
                {
                    minEdge[u] = g[v, u];
                    parent[u] = v;
                }
            }
        }
        return total;
    }

    static void Main()
    {
        // Вершины A, B, C, D, E = номера 0, 1, 2, 3, 4
        int[,] g = {
            {0, 2, 0, 6, 0},
            {2, 0, 3, 8, 5},
            {0, 3, 0, 0, 7},
            {6, 8, 0, 0, 9},
            {0, 5, 7, 9, 0}
        };

        Console.WriteLine("Рёбра минимального остовного дерева:");
        int total = PrimMst(g);
        Console.WriteLine("Общий вес: " + total);
    }
}
