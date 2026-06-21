using System.Collections;
using UnityEngine;

// Garantiza que el objeto tenga siempre un LineRenderer
[RequireComponent(typeof(LineRenderer))]
public class FuncionCuadratica : MonoBehaviour
{
    [Header("Coeficientes de la funcion")]
    public float a = 1f;   // coeficiente cuadratico
    public float b = 0f;   // coeficiente lineal
    public float c = 0f;   // termino constante

    public float drawSpeed = 0.02f;

    [Header("Rango de X")]
    public float xMin = -10f;
    public float xMax = 10f;

    // Mas puntos = curva mas suave
    public int resolution = 100;

    private LineRenderer lineRenderer;

    // void Start()
    // {
    //     lineRenderer = GetComponent<LineRenderer>();
    //     DibujarFuncionCuadratica();
    // }

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        // DibujarFuncionCuadratica();  // <- ya no la usamos (queda comentada)

        // Arranca la version animada
        StartCoroutine(AnimateQuadraticFunction());

        // Corrutina que dibuja la funcion punto a punto
        IEnumerator AnimateQuadraticFunction()
        {
            lineRenderer.positionCount = 0;

            float step = (xMax - xMin) / resolution;

            for (int i = 0; i <= resolution; i++)
            {
                float x = xMin + step * i;
                float y = a * x * x + b * x + c;

                // Agregamos un punto mas en cada iteracion
                lineRenderer.positionCount = i + 1;
                lineRenderer.SetPosition(i, new Vector3(x, y, 0));

                // Espera antes de dibujar el siguiente punto
                yield return new WaitForSeconds(drawSpeed);
            }
        }
    }

    



    void DibujarFuncionCuadratica()
    {
        lineRenderer.positionCount = resolution + 1;

        // Distancia en X entre punto y punto
        float step = (xMax - xMin) / resolution;

        for (int i = 0; i <= resolution; i++)
        {
            float x = xMin + step * i;
            float y = a * x * x + b * x + c;   // formula cuadratica
            lineRenderer.SetPosition(i, new Vector3(x, y, 0));
        }
    }
}
