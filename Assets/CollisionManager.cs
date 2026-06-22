using UnityEngine;

public class CollisionManager : MonoBehaviour
{
    private PhysicsObject[] objects;

    void FixedUpdate()
    {
        // Localiza todos los cuerpos simulados en la escena actual
        objects = FindObjectsOfType<PhysicsObject>();

        // Algoritmo de fuerza bruta (todos contra todos) para pares únicos
        for (int i = 0; i < objects.Length; i++)
        {
            for (int j = i + 1; j < objects.Length; j++)
            {
                ProcesarColision(objects[i], objects[j]);
            }
        }
    }

    void ProcesarColision(PhysicsObject A, PhysicsObject B)
    {
        // === 1. DETECCIÓN GEOMÉTRICA ===
        Vector3 posicionRelativa = B.transform.position - A.transform.position;
        float distancia = posicionRelativa.magnitude;
        float sumaRadios = A.radius + B.radius;

        // Si la distancia supera la suma de los radios, no intersectan
        if (distancia >= sumaRadios) return;

        // Evitar división por cero en superposición perfecta
        if (distancia == 0) return; 
        Vector3 normalImpacto = posicionRelativa / distancia; 

        // === 2. RESOLUCIÓN DE PENETRACIÓN (ANTI-CLIPPING) ===
        float profundidadPenetracion = sumaRadios - distancia;
        float inversaMasaA = A.mass == 0 ? 0 : 1f / A.mass;
        float inversaMasaB = B.mass == 0 ? 0 : 1f / B.mass;
        float totalInversas = inversaMasaA + inversaMasaB;

        if (totalInversas == 0) return; // Ambos objetos son estáticos

        // Separar proporcionalmente a sus masas para que no se traspasen
        float factorSuave = 0.6f; 
        Vector3 correccionPosicion = normalImpacto * (profundidadPenetracion / totalInversas) * factorSuave;

        A.transform.position -= correccionPosicion * inversaMasaA;
        B.transform.position += correccionPosicion * inversaMasaB;

        // === 3. CONSERVACIÓN DEL MOMENTO LINEAL ===
        Vector3 velocidadRelativa = A.velocity - B.velocity;
        float velocidadEnNormal = Vector3.Dot(velocidadRelativa, normalImpacto);

        // Si el producto punto es positivo, ya se están alejando del impacto
        if (velocidadEnNormal > 0) return;

        // Ley del coeficiente de restitución
        float e = Mathf.Min(A.restitution, B.restitution);

        // Cálculo escalar del impulso (j)
        float impulsoEscalar = -(1f + e) * velocidadEnNormal;
        impulsoEscalar /= totalInversas;

        // Aplicación del vector impulso final en direcciones opuestas
        A.velocity += (impulsoEscalar * inversaMasaA) * normalImpacto;
        B.velocity -= (impulsoEscalar * inversaMasaB) * normalImpacto;

        // === 4. ENVIAR DATOS AL ESQUEMA VISUAL ===
        A.lastImpactNormal = normalImpacto;
        A.showImpact = true;
        B.lastImpactNormal = -normalImpacto;
        B.showImpact = true;
    }
}