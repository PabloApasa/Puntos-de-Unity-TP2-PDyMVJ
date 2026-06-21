using UnityEngine;

public class RobotLuxTrayectoria : MonoBehaviour
{
    [Header("Objeto a mover")]
    public Transform robot;

    [Header("Altura en funcion del tiempo")]
    // Dibuja esta curva en el Inspector para que coincida con el grafico del TP.
    // Valores iniciales aproximados leidos del grafico:
    public AnimationCurve alturaVsTiempo = new AnimationCurve(
        new Keyframe(0f, 20f),
        new Keyframe(5f, 28f),
        new Keyframe(22f, 0f),
        new Keyframe(40f, 25f)
    );

    [Header("Reproduccion")]
    public float duracion = 40f;    // segundos del recorrido (eje t del grafico)
    public float escalaX = 0.25f;   // separacion horizontal para "ver" el avance
    public bool repetir = true;

    private float t = 0f;

    //correccion del primer recorrido 
    private TrailRenderer trail;

    void Start()
    {
        trail = robot.GetComponent<TrailRenderer>();

        t = 0f;
        robot.position = new Vector3(0f, alturaVsTiempo.Evaluate(0f), 0f);

        if (trail != null)
            trail.Clear();
    }

    void Update()
    {
        // Avanza el tiempo
        t += Time.deltaTime;

        if (t > duracion)
        {
            if (repetir) t = 0f;   // vuelve a empezar
            else t = duracion;     // se queda al final
        }

        // Lee la altura de la curva en el instante actual
        float altura = alturaVsTiempo.Evaluate(t);

        // Lo desplazamos en X segun el tiempo para ver la trayectoria
        robot.position = new Vector3(t * escalaX, altura, 0f);
    }
}
