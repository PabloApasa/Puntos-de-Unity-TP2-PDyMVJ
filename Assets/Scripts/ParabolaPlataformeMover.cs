using UnityEngine;

/// <summary>
/// Mueve una plataforma a lo largo de una parabola: y = ax^2 + bx + c
/// </summary>
public class ParabolaPlatformMover : MonoBehaviour
{
    [Header("Plataforma a mover")]
    public Transform platform;   // objeto que se movera

    [Header("Parametros de la parabola")]
    public float a = -0.1f;      // coeficiente cuadratico
    public float b = 0f;         // coeficiente lineal
    public float c = 2f;         // termino constante

    [Header("Rango de movimiento")]
    public float minX = -10f;
    public float maxX = 10f;

    [Header("Velocidad")]
    public float speed = 2f;     // velocidad horizontal

    private float currentX;
    private int direction = 1;   // 1 = derecha, -1 = izquierda

    void Start()
    {
        currentX = minX;
        UpdatePlatformPosition();
    }

    void Update()
    {
        MoveAlongParabola();
    }

    // Mueve de izquierda a derecha y rebota en los bordes
    void MoveAlongParabola()
    {
        currentX += direction * speed * Time.deltaTime;

        if (currentX > maxX) { currentX = maxX; direction = -1; }
        else if (currentX < minX) { currentX = minX; direction = 1; }

        UpdatePlatformPosition();
    }

    // Calcula Y con la parabola y actualiza la posicion
    ///void UpdatePlatformPosition()
    /// <summary>
    /// void UpdatePlatformPosition()
    /// </summary>entX * currentX + b * currentX + c;
    ///    platform.position = new Vector3(currentX, y, 0);
    /// <summary>
    /// }
    /// </summary>
    /// 

    void UpdatePlatformPosition()
    {
        // Posición sobre la parábola
        float y = a * currentX * currentX + b * currentX + c;
        platform.position = new Vector3(currentX, y, 0);

        // Cambiar dirección visual del sprite
        Vector3 scale = platform.localScale;
        scale.x = Mathf.Abs(scale.x) * (direction > 0 ? -1 : 1);
        platform.localScale = scale;
    }

    // Dibuja el vertice de la parabola como una esfera roja
    void OnDrawGizmos()
    {
        float vertexX = -b / (2f * a);   // x del vertice
        float vertexY = a * vertexX * vertexX + b * vertexX + c;

        Gizmos.color = Color.red;
        Gizmos.DrawSphere(new Vector3(vertexX, vertexY, 0), 0.2f);
    }
}
