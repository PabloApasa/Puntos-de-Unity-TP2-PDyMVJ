using UnityEngine;

public class EjesCartesianos : MonoBehaviour
{
    // Limites visibles del eje X (minimo y maximo)
    public float xMin = -6f;
    public float xMax = 6f;

    // Limites visibles del eje Y (minimo y maximo)
    public float yMin = -4f;
    public float yMax = 4f;

    // Grosor de las lineas
    public float lineWidth = 0.02f;

    // Material para renderizar las lineas (se asigna en el Inspector)
    public Material ejeMaterial;

    void Start()
    {
        // Eje X: linea horizontal de extremo a extremo
        CrearEje(Vector3.left * 1000, Vector3.right * 1000, "EjeX");

        // Eje Y: linea vertical de extremo a extremo
        CrearEje(Vector3.down * 1000, Vector3.up * 1000, "EjeY");
    }

    // Crea una linea entre dos puntos con un LineRenderer
    void CrearEje(Vector3 inicio, Vector3 fin, string nombre)
    {
        GameObject eje = new GameObject(nombre);
        var lr = eje.AddComponent<LineRenderer>();

        lr.positionCount = 2;          // dos puntos: inicio y fin
        lr.SetPosition(0, inicio);
        lr.SetPosition(1, fin);

        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.material = ejeMaterial;     // material del Inspector
        lr.useWorldSpace = true;       // coordenadas del mundo
        lr.sortingOrder = 10;          // se dibuja por encima de otros objetos
    }
}
