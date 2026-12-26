using System.Collections.Generic;
using UnityEngine;

public static class ProvincePathfinder
{
    public static List<Province> FindPath(Province start, Province goal)
    {
        List<Province> path = new List<Province>();
        if (start == null || goal == null) return path;
        if (start == goal)
        {
            path.Add(goal);
            return path;
        }

        Queue<Province> queue = new Queue<Province>();
        Dictionary<Province, Province> cameFrom = new Dictionary<Province, Province>();

        queue.Enqueue(start);
        cameFrom[start] = null;

        while (queue.Count > 0)
        {
            Province current = queue.Dequeue();
            if (current == goal) break;

            foreach (Province next in current.Neighbors)
            {
                if (next == null || cameFrom.ContainsKey(next)) continue;
                cameFrom[next] = current;
                queue.Enqueue(next);
            }
        }

        if (!cameFrom.ContainsKey(goal)) return path;

        for (Province step = goal; step != null; step = cameFrom[step])
        {
            path.Add(step);
        }
        path.Reverse();
        path.RemoveAt(0);
        return path;
    }
}