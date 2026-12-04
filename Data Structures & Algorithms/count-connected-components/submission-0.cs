public class Solution {
    public void DFS(List<List<int>> adj, int src, int[] vis)
    {
        vis[src] = 1;
        foreach(var v in adj[src])
        {
            if(vis[v] == 0)
                DFS(adj, v, vis);
        }
    }

    public int CountComponents(int n, int[][] edges) {
        List<List<int>> adj = new List<List<int>>(n);
        int components = 0;

        for (int i = 0; i <= n; i++)
            adj.Add(new List<int>());

        foreach(var edge in edges)
        {
            adj[edge[0]].Add(edge[1]);
            adj[edge[1]].Add(edge[0]);
        }

        int[] vis = new int[n];

        for(int i=0; i<n; i++)
        {
            if(vis[i] == 0)
            {
                components++;
                DFS(adj, i, vis);
            }
        }

        return components;
    }
}
