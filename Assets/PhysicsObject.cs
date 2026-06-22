using UnityEngine;

public class PhysicsObject : MonoBehaviour
{
    [Header("Configuración Física")]
    public Vector3 velocity;
    public float mass = 1f;
    [Range(0f, 1f)] public float restitution = 1f; 
    public float radius = 0.5f;

    [Header("Datos de Debug Visual")]
    [HideInInspector] public Vector3 lastImpactNormal;
    [HideInInspector] public bool showImpact = false;
    private float impactTimer = 0f;

    void FixedUpdate()
    {
        // 1. Integración matemática para el movimiento lineal discreto
        transform.position += velocity * Time.fixedDeltaTime;

        // 2. Temporizador para ocultar el vector de impacto rojo
        if (showImpact)
        {
            impactTimer += Time.fixedDeltaTime;
            if (impactTimer > 0.6f) 
            {
                showImpact = false;
                impactTimer = 0f;
            }
        }
    }

    // Dibujar los vectores en el Scene View y Game View (con Gizmos activos)
    void OnDrawGizmos()
    {
        // Vector de Velocidad (Verde)
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + velocity);

        // Vector de Impacto / Normal (Rojo)
        if (showImpact)
        {
            Gizmos.color = Color.red;
            // Dibujamos una línea gruesa imaginaria usando un Rayo
            Gizmos.DrawRay(transform.position, lastImpactNormal * 1.5f);
        }
    }
}