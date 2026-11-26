using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float bulletSpeed = 7f;
    [SerializeField] private GameObject bullet;
    [SerializeField] private GameObject gun;

    private void OnAttack()
    {
        Rigidbody2D playerBullet = Instantiate(bullet, gun.transform.position, transform.rotation).GetComponent<Rigidbody2D>();
        playerBullet.AddForce(transform.up * bulletSpeed, ForceMode2D.Impulse);
    }
}
