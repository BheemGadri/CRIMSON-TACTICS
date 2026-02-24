using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class enemy : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 3f;
    public float tileSpacing = 1f;
    public Obstacledata obstacledata;

    private bool isMoving = false;

    public void MoveTowardsPlayer()
    {
        if (isMoving) return;
        Vector2Int enemyPos = GetGridPosition(transform.position);
        Vector2Int playerPos = GetGridPosition(player.position);

        List<Vector2Int> path = find_path(enemyPos, playerPos);

        if (path != null && path.Count > 1)
        {
            path.RemoveAt(path.Count - 1);                                           // stops next to player
            StartCoroutine(MoveAlongPath(path));
        }
    }

    Vector2Int GetGridPosition(Vector3 worldPos)
    {
        return new Vector2Int(
            Mathf.RoundToInt(worldPos.x / tileSpacing),
            Mathf.RoundToInt(worldPos.z / tileSpacing)
        );
    }

    IEnumerator MoveAlongPath(List<Vector2Int> path)
    {
        isMoving = true;

        foreach (var step in path)
        {
            Vector3 targetPos =
                new Vector3(step.x * tileSpacing, 1f, step.y * tileSpacing);

            while (Vector3.Distance(transform.position, targetPos) > 0.05f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPos,
                    moveSpeed * Time.deltaTime
                );
            yield return null;
            }
            transform.position = targetPos;
        }

        isMoving = false;
    }

    // same as player for finding path 
    List<Vector2Int> find_path(Vector2Int start, Vector2Int target)
    {
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> camefrom = new Dictionary<Vector2Int, Vector2Int>();

        queue.Enqueue(start);
        camefrom[start] = start;

        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right }; // array for the controls 

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            if (current == target)
                break;

            foreach (var dir in directions)
            {
                Vector2Int next = current + dir;

                if (next.x < 0 || next.x >= obstacledata.width || next.y < 0 || next.y >= obstacledata.height)
                    continue;

                if (obstacledata.isblocked(next.x, next.y))
                    continue;

                if (!camefrom.ContainsKey(next))
                {
                    queue.Enqueue(next);
                    camefrom[next] = current;
                }
            }
        }
        if (!camefrom.ContainsKey(target))
        {
            return null;
        }

        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int step = target;

        while (step != start)
        {
            path.Add(step);
            step = camefrom[step];
        }

        path.Reverse();
        return path;

    }
}