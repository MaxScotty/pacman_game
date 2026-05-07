using UnityEngine;

public class Inky_Controller : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float rayDistance = 0.6f; //длина луча

    private Rigidbody2D rb;
    private Vector2 currentDirection;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentDirection = Vector2.right;
    }


    void FixedUpdate()
    {
        if (IsWallInFront())
        {
            ChangeDirection();
        }

        rb.linearVelocity = currentDirection * moveSpeed;
    }


    bool IsWallInFront()
    {
        Vector2 startPoint = (Vector2)transform.position + currentDirection * 0.4f;
        RaycastHit2D hit = Physics2D.Raycast(startPoint, currentDirection, rayDistance);
        Debug.DrawRay(startPoint, currentDirection * rayDistance, Color.red);

        if (hit.collider != null)
        {
            Debug.Log("Луч попал в: " + hit.collider.gameObject.name + ", тег: " + hit.collider.tag);
            return hit.collider.CompareTag("Collision");
        }
        else
        {
            Debug.Log("Луч никуда не попал. Начальная точка: " + startPoint + ", направление: " + currentDirection);
            return false;
        }
    }


    void ChangeDirection()
    {
        Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

        for (int i = 0; i < directions.Length; i++)
        {
            Vector2 temp = directions[i];
            int randomIndex = Random.Range(i, directions.Length);
            directions[i] = directions[randomIndex];
            directions[randomIndex] = temp;
        }

        foreach (Vector2 dir in directions)
        {
            if (dir == -currentDirection)
            {
                Debug.Log("Пропускаю направление назад: " + dir);
                continue;
            }

            Vector2 startPoint = (Vector2)transform.position + dir * 0.4f;
            RaycastHit2D hit = Physics2D.Raycast(startPoint, dir, rayDistance);
            Debug.DrawRay(startPoint, dir * rayDistance, Color.green);

            if (hit.collider == null)
            {
                Debug.Log("Нашёл свободное направление: " + dir);
                currentDirection = dir;
                return;
            }
            else if (!hit.collider.CompareTag("Collision"))
            {
                Debug.Log("Направление " + dir + " занято объектом без тега Collision: " + hit.collider.gameObject.name);
                currentDirection = dir;
                return;
            }
            else
            {
                Debug.Log("Направление " + dir + " заблокировано стеной: " + hit.collider.gameObject.name);
            }
        }

        Debug.LogWarning("Все направления заблокированы! Разворачиваюсь назад");
        currentDirection = -currentDirection;
    }
}
