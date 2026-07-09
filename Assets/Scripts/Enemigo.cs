using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Enemigo : MonoBehaviour

{
    [SerializeField] private Transform SpawnBullet;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject bulletPrefab;

    [SerializeField] private float visionBange;
    [SerializeField] private float shootDelay;
    [SerializeField] private float movementTime;
    [SerializeField] private float movementRange;
    private bool canShoot;
    void Start()
    {
        StartCoroutine(Shoot());
        StartCoroutine(RandomMove());
    }
    void Update()
    {
        DetectedPlayer();
    }

    void DetectedPlayer()
    {
        if (player != null)
        {
            transform.LookAt(player);
            float distance = Vector3.Distance(
            transform.position, player.position);
            if (distance < visionBange && canShoot)
            {
                StartCoroutine(Shoot());
            }
        }
    }
    IEnumerator Shoot()
    {

        canShoot = false;
        yield return new WaitForSeconds(shootDelay);
        Instantiate(bulletPrefab, SpawnBullet.position, SpawnBullet.rotation);
        canShoot = true;
    }
    IEnumerator RandomMove()
    {
        while (true)
        {
            Vector3 destino = transform.position + new Vector3(Random.Range(-movementRange, movementRange), 0, Random.Range(-movementRange, movementRange));
            float tiempo = 0;
            Vector3 inicio = transform.position;
            while (tiempo < movementTime)
            {
                transform.position = Vector3.Lerp(inicio, destino, tiempo / movementTime);
                tiempo += Time.deltaTime;
                yield return null;
            }
            transform.position = destino;
            yield return new WaitForSeconds(1f);
        }
    }
}