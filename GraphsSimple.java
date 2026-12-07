import java.util.LinkedList;
import java.util.Queue;

public class GraphsSimple {

    static int[][] graph = {
        //A  B  C  D  E  F  G  H
        {0, 1, 0, 1, 1, 0, 0, 0},  // A
        {1, 0, 1, 1, 1, 0, 0, 0},  // B
        {0, 1, 0, 0, 0, 1, 0, 0},  // C
        {1, 1, 0, 0, 0, 0, 0, 0},  // D
        {1, 1, 0, 0, 0, 1, 0, 0},  // E
        {0, 0, 1, 0, 1, 0, 1, 1},  // F
        {0, 0, 0, 0, 0, 1, 0, 1},  // G
        {0, 0, 0, 0, 0, 1, 1, 0}   // H
    };

    // Поиск в ширину: сначала все соседи потом соседи соседей
    static void bfs(int start) {
        boolean[] visited = new boolean[graph.length];   // был ли в вершине (сначала везде false)
        Queue<Integer> queue = new LinkedList<>();

        visited[start] = true;
        queue.add(start);

        while (!queue.isEmpty()) {
            int v = queue.remove();    // берём первого из очереди
            System.out.print((char) ('A' + v) + " ");

            for (int next = 0; next < graph.length; next++) {
                if (graph[v][next] == 1 && !visited[next]) {
                    visited[next] = true;
                    queue.add(next);  // ставим в конец очереди
                }
            }
        }
        System.out.println();
    }

    // Поиск в глубину: идём по одной ветке до конца, потом возвращаемся
    static void dfs(int v, boolean[] visited) {
        visited[v] = true;
        System.out.print((char) ('A' + v) + " ");

        for (int next = 0; next < graph.length; next++) {
            if (graph[v][next] == 1 && !visited[next]) {
                dfs(next, visited); // идём вглубь
            }
        }
    }

    public static void main(String[] args) {
        System.out.print("BFS: ");
        bfs(0);// 0 - это вершина A

        System.out.print("DFS: ");
        dfs(0, new boolean[graph.length]);
        System.out.println();
    }
}
