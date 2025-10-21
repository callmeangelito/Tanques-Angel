using UnityEngine;
using Tanks.Complete; // Importa el namespace donde está TankHealth

public class EnemyBullet : MonoBehaviour
{
    public float damage = 20f;
    public float speed = 25f;
    public float lifeTime = 5f;

    private void Start()
    {
        // Destruye la bala después de un tiempo para evitar acumulación
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        // Movimiento simple hacia adelante
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"🔴 Colisión detectada con: {other.name}");

        if (other.CompareTag("Player"))
        {
            // Buscar el TankHealth en el objeto o en su padre
            TankHealth health = other.GetComponentInParent<TankHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
                Debug.Log($"💥 El tanque {other.name} recibió {damage} de daño");
            }
            else
            {
                Debug.Log($"⚠️ No se encontró TankHealth en {other.name}");
            }

            // Destruir la bala después del impacto
            Destroy(gameObject);
        }
        else if (!other.CompareTag("Enemy")) // evitar que choque con su propia torreta
        {
            Destroy(gameObject);
        }
    }
}
