using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Stage stage;
    private Animator animator;
    public int currentTileId;

    private Coroutine coMoveOneTile;
    private Coroutine coMovePath;
    public float moveTime = 0.5f;
    private float currentMoveTime = 0f;
    private bool isMoving = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        var findGo = GameObject.FindWithTag("Map");
        animator.speed = 0;
        stage = findGo.GetComponent<Stage>();
    }

    private void Update()
    {
        animator.speed = isMoving ? 1 : 0;

        var direction = Sides.None;

        if (Input.GetKey(KeyCode.UpArrow))
        {
            direction = Sides.Top;
        }
        else if(Input.GetKey(KeyCode.DownArrow))
        {
            direction = Sides.Bottom;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            direction = Sides.Right;
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            direction = Sides.Left;
        }

        if (direction != Sides.None)
        {
            var targetTile = stage.Map.tiles[currentTileId].adjacents[(int)direction];
            if (targetTile != null && targetTile.CanMove && !isMoving)
            {
                if (coMoveOneTile != null)
                {
                    StopCoroutine(coMoveOneTile);
                    coMoveOneTile = null;
                }

                coMoveOneTile = StartCoroutine(CoMoveTo(targetTile.Id));
            }
        }
    }

    public void MoveTo(int tileId)
    {
        currentTileId = tileId;
        transform.position = stage.GetTilePos(tileId);
        stage.UpdateFow(currentTileId);
    }

    private List<int> currentPath;
    public void ClickToMove(List<int> tiles)
    {
        if (coMovePath != null)
        {
            StopCoroutine(coMovePath);
            coMovePath = null;
        }

        currentPath = tiles;
        coMovePath = StartCoroutine(CoClickToMove(currentPath));
    }

    public void MoveTo(int x, int y)
    {

    }

    IEnumerator CoMoveTo(int tileId)
    {
        isMoving = true;

        var startPos = stage.GetTilePos(currentTileId);
        var targetPos = stage.GetTilePos(tileId);

        while (currentMoveTime < moveTime)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, currentMoveTime / moveTime);
            currentMoveTime += Time.deltaTime;
            yield return null;
        }

        currentMoveTime = 0f;
        currentTileId = tileId;
        stage.UpdateFow(currentTileId);
        coMoveOneTile = null;

        isMoving = false;
    }

    public IEnumerator CoClickToMove(List<int> path)
    {
        for (int i = 1; i < path.Count; i++)
        {
            if (coMoveOneTile != null)
            {
                yield return coMoveOneTile;
                coMoveOneTile = null;
            }

            coMoveOneTile = StartCoroutine(CoMoveTo(path[i]));
            yield return coMoveOneTile;
        }
    }
}
