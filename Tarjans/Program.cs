var finder = new BridgeFinder();

// Example 1: Classic bridge graph
var edges1 = new List<(int, int)>
        {
            (0, 1), (1, 2), (2, 0), // triangle
            (2, 3), (3, 4)         // chain hanging off
        };
Console.WriteLine("Test 1 bridges:");
foreach (var b in finder.FindBridges(5, edges1))
{
    Console.WriteLine($"{b.u} - {b.v}");
}
// Output: 2-3, 3-4

// Example 2: No bridges (complete cycle)
var edges2 = new List<(int, int)> { (0, 1), (1, 2), (2, 0) };
Console.WriteLine("\nTest 2 bridges:");
foreach (var b in finder.FindBridges(3, edges2))
{
    Console.WriteLine($"{b.u} - {b.v}");
}
// Output: (none)

public class BridgeFinder
{
    private int time = 0;

    public List<(int u, int v)> FindBridges(int n, List<(int u, int v)> edges)
    {
        // Build adjacency list
        var adj = new List<int>[n];
        for (var i = 0; i < n; i++)
        {
            adj[i] = [];
        }

        foreach (var (u, v) in edges)
        {
            adj[u].Add(v);
            adj[v].Add(u);
        }

        var disc = new int[n];
        var low = new int[n];
        var parent = new int[n];

        // Properly initialize all arrays
        Array.Fill(disc, -1);
        Array.Fill(low, -1);
        Array.Fill(parent, -1);

        var bridges = new List<(int, int)>();

        // Handle forest (multiple connected components)
        for (var i = 0; i < n; i++)
        {
            if (disc[i] == -1)
            {
                DFS(i, adj, disc, low, parent, bridges);
            }
        }

        // Sort bridges for consistent output (optional)
        bridges.Sort();
        return bridges;
    }

    private void DFS(int u, List<int>[] adj, int[] disc, int[] low, int[] parent, List<(int, int)> bridges)
    {
        disc[u] = low[u] = time++;

        foreach (int v in adj[u])
        {
            if (disc[v] == -1) // v not visited
            {
                parent[v] = u;
                DFS(v, adj, disc, low, parent, bridges);

                low[u] = Math.Min(low[u], low[v]);

                // Bridge found!
                if (low[v] > disc[u])
                {
                    int a = Math.Min(u, v);
                    int b = Math.Max(u, v);
                    bridges.Add((a, b));
                }
            }
            else if (v != parent[u]) // Back edge to ancestor
            {
                low[u] = Math.Min(low[u], disc[v]);
            }
        }
    }
}