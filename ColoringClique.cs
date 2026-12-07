using System;
using System.Collections.Generic;

class ColoringClique
{
    static int[] Coloring(int[,] g)
    {
        int n = g.GetLength(0);
        int[] color = new int[n];
        for (int i = 0; i < n; i++)
        {
            color[i] = -1;
        }

        for (int v = 0; v < n; v++)
        {
            bool[] used = new bool[n];
            for (int u = 0; u < n; u++)
            {
                if (g[v, u] == 1 && color[u] != -1)
                {
                    used[color[u]] = true;
                }
            }

            int c = 0;
            while (used[c])
            {
                c++;
            }
            color[v] = c;
        }
        return color;
    }

    static List<int> Clique(int[,] g)
    {
        int n = g.GetLength(0);
        List<int> best = new List<int>();

        for (int start = 0; start < n; start++)
        {
            List<int> clique = new List<int> { start };

            for (int v = 0; v < n; v++)
            {
                if (v == start) continue;

                bool ok = true;
                foreach (int u in clique)
                {
                    if (g[v, u] == 0)
                    {
                        ok = false;
                        break;
                    }
                }
                if (ok)
                {
                    clique.Add(v);
                }
            }

            if (clique.Count > best.Count)
            {
                best = clique;
            }
        }
        return best;
    }

    static void Main()
    {
        int[,] g = {
            {0, 1, 1, 1, 0, 0},
            {1, 0, 1, 1, 0, 0},
            {1, 1, 0, 1, 0, 0},
            {1, 1, 1, 0, 1, 1},
            {0, 0, 0, 1, 0, 1},
            {0, 0, 0, 1, 1, 0}
        };

        int[] color = Coloring(g);
        Console.WriteLine("Раскраска:");
        int colorsCount = 0;
        for (int i = 0; i < color.Length; i++)
        {
            Console.WriteLine((char)('A' + i) + " : цвет " + color[i]);
            colorsCount = Math.Max(colorsCount, color[i] + 1);
        }
        Console.WriteLine("Всего цветов: " + colorsCount);

        List<int> clique = Clique(g);
        Console.Write("Клика: ");
        foreach (int v in clique)
        {
            Console.Write((char)('A' + v) + " ");
        }
        Console.WriteLine("(размер " + clique.Count + ")");
    }
}
