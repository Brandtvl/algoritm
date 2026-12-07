using System;
using System.Collections.Generic;

class Kahn
{
    static List<int> KahnSort(List<List<int>> graph)
    {
        int n = graph.Count;

 // 1) Считаем, сколько стрелок входит в каждую вершину
        int[] inCount = new int[n];
        for (int v = 0; v < n; v++)
        {
            foreach (int next in graph[v])
            {
                inCount[next]++;
            }
        }

// 2) В очередь кладём вершины, в которые не входит ни одна стрелка
        Queue<int> queue = new Queue<int>();
        for (int v = 0; v < n; v++)
        {
            if (inCount[v] == 0)
            {
                queue.Enqueue(v);
            }
        }

        List<int> result = new List<int>();
        while (queue.Count > 0)
        {
            int v = queue.Dequeue();// берём вершину без входящих стрелок
            result.Add(v);

            foreach (int next in graph[v])      // "удаляем" её: убираем её стрелки
            {
                inCount[next]--;
                if (inCount[next] == 0)// у соседа не осталось входящих - он готов
                {
                    queue.Enqueue(next);
                }
            }
        }

// 3) Если в ответ попали не все вершины, в графе есть цикл
        if (result.Count != n)
        {
            return null;
        }
        return result;
    }

    static void Print(List<int> order)
    {
        if (order == null)
        {
            Console.WriteLine("Есть цикл, сортировка невозможна");
            return;
        }
        foreach (int v in order)
        {
            Console.Write((char)('A' + v) + " ");
        }
        Console.WriteLine();
    }

    static void Main()
    {
        // Стрелки: A->B A->С B->D C->D D->E
        List<List<int>> graph = new List<List<int>>();
        graph.Add(new List<int> { 1, 2 });  // A
        graph.Add(new List<int> { 3 });  // B
        graph.Add(new List<int> { 3 }); // C
        graph.Add(new List<int> { 4 });   // D
        graph.Add(new List<int>());     // E
        Print(KahnSort(graph));

        // Граф с циклом: A->B B->C C->B
        List<List<int>> withCycle = new List<List<int>>();
        withCycle.Add(new List<int> { 1 }); // A
        withCycle.Add(new List<int> { 2 }); // B
        withCycle.Add(new List<int> { 1 }); // C
        Print(KahnSort(withCycle));
    }
}
