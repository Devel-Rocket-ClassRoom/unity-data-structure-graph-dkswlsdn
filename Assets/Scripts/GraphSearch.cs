using JetBrains.Annotations;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class GraphSearch
{
    private Graph graph;
    public List<GraphNode> path = new List<GraphNode>();

    public void Init(Graph graph)
    {
        this.graph = graph;
    }

    public void DFS(GraphNode node)
    {
        path.Clear();

        var visited = new HashSet<GraphNode>();
        var stack = new Stack<GraphNode>();

        stack.Push(node);
        visited.Add(node);

        while (stack.Count > 0)
        {
            var currentNode = stack.Pop();
            path.Add(currentNode);

            foreach (var adjacent in currentNode.adjacents)
            {
                if (!adjacent.CanVisit || visited.Contains(adjacent)) continue;

                visited.Add(adjacent);
                stack.Push(adjacent);
            }
        }
    }

    public void DFS_Recursive(GraphNode node)
    {
        path.Clear();
        DFS_Recursive(node, new HashSet<GraphNode>());
    }

    public void DFS_Recursive(GraphNode node, HashSet<GraphNode> visited)
    {
        path.Add(node);
        visited.Add(node);

        foreach (var adjacent in node.adjacents)
        {
            if (!adjacent.CanVisit || visited.Contains(adjacent)) continue;
            
            DFS_Recursive(adjacent, visited);
        }
    }

    public void BFS(GraphNode node)
    {
        path.Clear();

        var visited = new HashSet<GraphNode>();
        var queue = new Queue<GraphNode>();

        queue.Enqueue(node);
        visited.Add(node);

        while (queue.Count > 0)
        {
            var currentNode = queue.Dequeue();
            path.Add(currentNode);

            foreach (var adjacent in currentNode.adjacents)
            {
                if (!adjacent.CanVisit || visited.Contains(adjacent)) continue;

                visited.Add(adjacent);
                queue.Enqueue(adjacent);
            }
        }
    }

    public void BFS_PathFind(GraphNode startNode, GraphNode endNode)
    {
        path.Clear();
        graph.ResetPrevious();

        if (!endNode.CanVisit) return;

        var visited = new HashSet<GraphNode>();
        var queue = new Queue<GraphNode>();

        queue.Enqueue(startNode);
        visited.Add(startNode);

        while (queue.Count > 0)
        {
            var currentNode = queue.Dequeue();
            if (currentNode == endNode) break;

            foreach (var adjacent in currentNode.adjacents)
            {
                if (!adjacent.CanVisit || visited.Contains(adjacent)) continue;

                visited.Add(adjacent);
                queue.Enqueue(adjacent);
                adjacent.previous = currentNode;
            }
        }

        if (endNode.previous == null)
        {
            return;
        }

        for (GraphNode node = endNode; node.previous != null; node = node.previous)
        {
            path.Add(node);
        }

        path.Add(startNode);
        path.Reverse();
    }

    public void Dijkstra(GraphNode startNode, GraphNode endNode)
    {
        path.Clear();
        graph.ResetPrevious();

        var visited = new HashSet<GraphNode>();
        var queue = new PriorityQueue<GraphNode, int>();
        int[] distance = new int[graph.nodes.Length];

        for (int i = 0; i < distance.Length; i++)
        {
            distance[i] = int.MaxValue;
        }

        distance[startNode.id] = 0;

        queue.Enqueue(startNode, 0);

        while (queue.Count > 0)
        {
            var currentNode = queue.Dequeue();
            if (currentNode.value.Equals(endNode)) { break; }
            if (visited.Contains(currentNode.value)) continue;
            visited.Add(currentNode.value);

            foreach (var adjacent in currentNode.value.adjacents)
            {
                if (!adjacent.CanVisit) continue;

                int newDist = distance[currentNode.value.id] + adjacent.weight;

                if (newDist < distance[adjacent.id])
                {
                    distance[adjacent.id] = newDist;

                    if (!visited.Contains(adjacent))
                        queue.Enqueue(adjacent, newDist);

                    adjacent.previous = currentNode.value;
                }
            }
        }

        if (endNode.previous == null) { Debug.Log(0); return; }

        for (GraphNode node = endNode; node.previous != null; node = node.previous)
        {
            path.Add(node);
        }

        path.Add(startNode);
        path.Reverse();
    }

    public void AStar(GraphNode startNode, GraphNode endNode)
    {
        path.Clear();
        graph.ResetPrevious();

        var visited = new HashSet<GraphNode>();
        var queue = new PriorityQueue<GraphNode, int>();
        int[] distance = new int[graph.nodes.Length];

        for (int i = 0; i < distance.Length; i++)
        {
            distance[i] = int.MaxValue;
        }

        distance[startNode.id] = 0;

        queue.Enqueue(startNode, 0);

        while (queue.Count > 0)
        {
            var currentNode = queue.Dequeue();
            if (currentNode.value.Equals(endNode)) { break; }
            if (visited.Contains(currentNode.value)) continue;
            visited.Add(currentNode.value);

            foreach (var adjacent in currentNode.value.adjacents)
            {
                if (!adjacent.CanVisit) continue;

                int newDist = distance[currentNode.value.id] + adjacent.weight;

                if (newDist < distance[adjacent.id])
                {
                    distance[adjacent.id] = newDist;

                    if (!visited.Contains(adjacent))
                        queue.Enqueue(adjacent, newDist + Heuristic(adjacent, endNode));

                    adjacent.previous = currentNode.value;
                }
            }
        }

        if (endNode.previous == null) { Debug.Log(0); return; }

        for (GraphNode node = endNode; node.previous != null; node = node.previous)
        {
            path.Add(node);
        }

        path.Add(startNode);
        path.Reverse();
    }

    private int Heuristic(GraphNode a, GraphNode b)
    {
        int ax = a.id % graph.cols;
        int ay = a.id / graph.cols;

        int bx = b.id % graph.cols;
        int by = b.id / graph.cols;

        return Mathf.Abs(ax - bx) + Mathf.Abs(ay - by);
    }
}
