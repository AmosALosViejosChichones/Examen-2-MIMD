using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Bala : MonoBehaviour
{
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float bulletTime;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        StartCoroutine(DestroyBullet());
    }

    // Update is called once per frame

    void Update()
    {
        MoveBullet();
    }
    void MoveBullet()
    {
        rb.linearVelocity = gameObject.transform.forward * bulletSpeed;
    }
    private IEnumerator DestroyBullet()
    {
        yield return new WaitForSeconds(bulletTime);
        Destroy(gameObject);
    }
}