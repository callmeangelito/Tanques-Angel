using UnityEngine;
using Tanks.Complete; // asegúrate de tener esta referencia para TankHealth

public class TurretEnemy : MonoBehaviour
{
    [Header("Configuración de disparo")]
    public float detectionRange = 20f;
    public float fireRate = 1.5f;
    public float bulletSpeed = 25f;
    public float bulletDamage = 20f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    private float lastFireTime;

    void Update()
    {
        GameObject player = FindClosestTank();

        if (player != null)
        {
            Vector3 dir = player.transform.position - transform.position;
            dir.y = 0;

            float distance = Vector3.Distance(transform.position, player.transform.position);
            if (distance <= detectionRange)
            {
                transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 2);

                if (Time.time - lastFireTime >= fireRate)
                {
                    Fire();
                    lastFireTime = Time.time;
                }
            }
        }
    }

    GameObject FindClosestTank()
    {
        GameObject[] tanks = GameObject.FindGameObjectsWithTag("Player");
        GameObject closest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject t in tanks)
        {
            float dist = Vector3.Distance(transform.position, t.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = t;
            }
        }

        return closest;
    }

    void Fire()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        if (rb != null)
            rb.AddForce(firePoint.forward * bulletSpeed, ForceMode.Impulse);

        Destroy(bullet, 3f);
    }
}
