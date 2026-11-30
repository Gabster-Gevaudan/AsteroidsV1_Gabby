using UnityEngine;

public class HealPellet : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private int _collisionHeal = 1;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        MoveShip ship = collision.gameObject.GetComponent<MoveShip>();
        if (ship != null)
        {
            ship.Heal(_collisionHeal);
        }
        Destroy(gameObject);
    }

    private void Update()
    {
        transform.position += Vector3.left * _speed * Time.deltaTime;
        Vector2 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        if (screenPos.x < 0)
        {
            Destroy(gameObject);
        }
    }
}
