using System;
using System.Collections.Generic;
using UnityEngine;

public class PriorityQueue<TValue, TPriority> where TPriority : IComparable<TPriority>
{
    private readonly List<(TValue value, TPriority priority)> heap = new List<(TValue, TPriority)>();
    public int Count => heap.Count;


    public void Enqueue(TValue value, TPriority priority)
    {
        if (heap.Contains((value, priority)))
        {
            
        }
        else
        {
            heap.Add((value, priority));
        }

        int node = heap.Count - 1;

        while (node != 0)
        {
            if (heap[node].priority.CompareTo(heap[ParentNode(node)].priority) < 0)
            {
                Swap(node, ParentNode(node));
                node = ParentNode(node);
            }
            else break;
        }
    }

    public (TValue value, TPriority priority) Dequeue()
    {
        var result = heap[0];
        Swap(0, heap.Count - 1);
        heap.RemoveAt(heap.Count - 1);

        int node = 0;

        while (LeftChild(node) < heap.Count)
        {
            int minNode = node;

            if (heap[node].priority.CompareTo(heap[LeftChild(node)].priority) > 0)
            {
                minNode = LeftChild(node);
            }
            if (RightChild(node) < heap.Count && heap[minNode].priority.CompareTo(heap[RightChild(node)].priority) > 0)
            {
                minNode = RightChild(node);
            }

            if (node == minNode) break;

            Swap(node, minNode);
            node = minNode;
        }

        return result;
    }

    public (TValue value, TPriority priority) Peak()
    {
        return heap[0];
    }

    private int ParentNode(int node) => (node - 1) / 2;
    private int LeftChild(int node) => node * 2 + 1;
    private int RightChild(int node) => node * 2 + 2;

    private void Swap(int a, int b)
    {
        var temp = heap[a];
        heap[a] = heap[b];
        heap[b] = temp;
    }
}
