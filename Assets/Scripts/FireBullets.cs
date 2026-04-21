using Unity.VisualScripting;
using UnityEngine;

public class FireBullets : MonoBehaviour
{
    [SerializeField] private int bulletsAmmount = 10;

    [SerializeField] private float startAngle = 90f, endAngle = 270f;

    private Vector2 bulletMoveDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(Fire), 0f, 2f);
    }

    private void Fire()
    {
        float angleStep = (endAngle - startAngle) / bulletsAmmount;
        float angle = startAngle;

        for (int i = 0; i < bulletsAmmount; i++)
        {
            float bulDirXPosition = transform.position.x + Mathf.Sin(angle * Mathf.PI / 180);
            float bulDirYPosition = transform.position.y + Mathf.Cos(angle * Mathf.PI / 180);

            Vector3 bulMoveVector = new(bulDirXPosition, bulDirYPosition, 0f);
            bulletMoveDirection = (bulMoveVector - transform.position).normalized;

            GameObject bul = BulletPool.bulletPoolInstance.GetBullet();
            bul.transform.SetPositionAndRotation(transform.position, transform.rotation);
            bul.SetActive(true);
            bul.GetComponent<BulletMovement>().SetMoveDirection(bulletMoveDirection);

            angle += angleStep;
        }
    }
}
