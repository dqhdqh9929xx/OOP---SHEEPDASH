using UnityEngine;
using System.Collections;

public class Sheep : MonoBehaviour, ISheep
{
    public MoveDirection direction;
    public float speed = 5f;

    public Vector2Int gridPos;

    private bool isMoving = false;
    private Coroutine moveCoroutine;

    void Start()
    {
        Debug.Log(name + " START at grid: " + gridPos);

        transform.position = GridManager.Instance.GridToWorld(gridPos);
    }

    public void SetDirection(MoveDirection dir)
    {
        direction = dir;
    }

    public void OnTouched()
    {
        Debug.Log("OnTouched gọi vào: " + name);

        if (isMoving)
        {
            Debug.Log("Đang di chuyển → bỏ qua");
            return;
        }

        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);

        moveCoroutine = StartCoroutine(MoveRoutine());
    }

    IEnumerator MoveRoutine()
    {
        Debug.Log("Start MoveRoutine");

        isMoving = true;

        Vector2Int dir = GetGridDirection();
        Vector2Int nextPos = gridPos + dir;

        Debug.Log("Move từ " + gridPos + " → " + nextPos);

        if (!GridManager.Instance.IsValid(nextPos))
        {
            Debug.Log("INVALID GRID");
            isMoving = false;
            yield break;
        }

        if (GridManager.Instance.IsBlocked(nextPos))
        {
            Debug.Log("BỊ BLOCK");
            isMoving = false;
            yield break;
        }

        Vector2 start = GridManager.Instance.GridToWorld(gridPos);
        Vector2 target = GridManager.Instance.GridToWorld(nextPos);

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * speed;
            transform.position = Vector2.Lerp(start, target, t);
            yield return null;
        }

        transform.position = target;
        gridPos = nextPos;

        Debug.Log("Move DONE → New Pos: " + gridPos);

        isMoving = false;
    }

    Vector2Int GetGridDirection()
    {
        switch (direction)
        {
            case MoveDirection.Up: return Vector2Int.up;
            case MoveDirection.Down: return Vector2Int.down;
            case MoveDirection.Left: return Vector2Int.left;
            case MoveDirection.Right: return Vector2Int.right;
        }
        return Vector2Int.zero;
    }
}