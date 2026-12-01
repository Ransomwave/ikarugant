using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Projectile : MonoBehaviour {

    private const float SPEED = 6f;
    private const float LIFETIME = 5f;

    private Rigidbody2D _rigidbody;
    private BoxCollider2D _collider;
    private SpriteRenderer _spriteRenderer;

    [SerializeField] private Sprite _whiteSprite;
    [SerializeField] private Sprite _blackSprite;

    private void Awake() {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<BoxCollider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (CompareTag(Colors.White)) {
            // print("White");
            _spriteRenderer.sprite = _whiteSprite;
        } else if (CompareTag(Colors.Black)) {
            // print("Black");
            _spriteRenderer.sprite = _blackSprite;
        }
    }

    private void FixedUpdate() {
        // transform.up is the local up direction of the projectile, which is the direction it is facing
        // vector3.up is the global up direction, which is always (0, 1, 0)
        _rigidbody.MovePosition(transform.position + transform.up * SPEED * Time.fixedDeltaTime);
    }

    // private void OnTriggerEnter2D(Collider2D collision) {
    //     if (collision.gameObject.TryGetComponent<PlayerShip>(out _) ||
    //     collision.gameObject.TryGetComponent<EnemyShip>(out _)) {
    //         Destroy(gameObject);
    //     }
    // }
}