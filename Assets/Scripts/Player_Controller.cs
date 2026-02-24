using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Player_Controller : MonoBehaviour
{
    public float speed = 3f;
    public float tilespace = 1f;
    public Obstacledata obstacledata;

    private bool isMoving = false;

    void Update()
    {
        if (isMoving) return;

        if (Input.GetMouseButtonDown(0))
        {
            move();
        }

    }

    void move()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Tile tile = hit.collider.GetComponent<Tile>();

            if (tile != null)
            {
                                                                         //player's current position
                Vector2Int start = new Vector2Int(Mathf.RoundToInt(transform.position.x / tilespace), Mathf.RoundToInt(transform.position.z / tilespace));

                                                                        // clicked tiles position 
                Vector2Int target = new Vector2Int(tile.x, tile.y);

                List<Vector2Int> path  = find_path(start, target);      // calling the path finding function

                if (path != null)                                       // move if path is there
                {
                    StartCoroutine(move_on_path(path));
                }
            }

        }
    }

                                                                        // function for pathfiding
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

    IEnumerator move_on_path( List<Vector2Int> path)
    {
        isMoving = true;

        foreach ( var step  in path)
        {
            Vector3 targetposition = new Vector3(step.x * tilespace, 1f , step.y * tilespace);

            while (Vector3.Distance(transform.position, targetposition)> 0.05f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetposition, speed * Time.deltaTime);

                yield return null;
            }

            transform.position = targetposition;
        }
        isMoving= false;

        FindFirstObjectByType<enemy>().MoveTowardsPlayer();
    }



}