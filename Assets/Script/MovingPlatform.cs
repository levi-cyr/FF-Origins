using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float speed = 2;
    public float currentSpeed = 2;
    public int startingPoint;
    public Transform[] points;

    int index;
    void Start()
    {
        currentSpeed = speed;
        transform.position = points[startingPoint].position;
    }

    void Update()
    {
        if(Vector2.Distance(transform.position, points[index].position) < 0.02f)
        {
            index++;
            if (index == points.Length)
            {
                index = 0;
            }
        }

        transform.position = Vector2.MoveTowards(transform.position, points[index].position, currentSpeed * Time.deltaTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        collision.transform.SetParent(transform);

        if (CompareTag("Vertical Plataform"))
        {
            speed = 2;
            currentSpeed = speed;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        collision.transform.SetParent(null);
    }

    void OnDrawGizmos() // debug
    {
        if (points == null || points.Length == 0) return;

        Gizmos.color = Color.cyan;

        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] == null) continue;

            // Desenha uma esfera em cada ponto do array
            Gizmos.DrawWireSphere(points[i].position, 0.2f);

            // Liga o ponto atual ao próximo (e o último de volta ao primeiro)
            Transform nextPoint = points[(i + 1) % points.Length];
            if (nextPoint != null)
            {
                Gizmos.DrawLine(points[i].position, nextPoint.position);
            }
        }
    }
}
