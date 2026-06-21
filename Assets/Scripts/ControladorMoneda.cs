using UnityEngine;

public class MovimientoDiagonal : MonoBehaviour
{
    public Vector2 puntoA = new Vector2(0, 1);
    public Vector2 puntoB = new Vector2(10, 6);

    public float velocidad = 2f;

    private Vector2 target;

    void Start()
    {
        target = puntoB;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            target,
            velocidad * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, target) < 0.01f)
        {
            target = (target == puntoA) ? puntoB : puntoA;
        }
        
        
        ///ejemplo  y = 0.5x + 1
        ///float x = transform.position.x + velocidad * Time.deltaTime;
        ///float y = 0.5f * x + 1f;
        ///transform.position = new Vector2(x, y);
    }
}
