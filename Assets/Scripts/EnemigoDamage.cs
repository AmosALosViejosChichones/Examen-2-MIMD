using UnityEngine;

public class EnemigoDamage : MonoBehaviour
{
    public int damage;
    public GameObject Player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            Player.GetComponent<DatosJugador>().vidaPlayer -= damage;
        }
    }
}