using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
[RequireComponent(typeof(Rigidbody2D))]

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Projectile : PooledObject {

    private const float SPEED = 6f;
    private const float LIFETIME = 5f;

    private Rigidbody2D _rigidbody;
    private BoxCollider2D _collider;
    private SpriteRenderer _spriteRenderer;

    [SerializeField] private Sprite _whiteSprite;
    [SerializeField] private Sprite _blackSprite;
    [SerializeField] private Light2D _light;

    private void Awake() {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<BoxCollider2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public override void OnSpawn() {
        StartCoroutine(HandleLifetime());
    }

    public void Initialize(string colorTag, int layer) {
        tag = colorTag;
        gameObject.layer = layer;
        _spriteRenderer.sprite = colorTag == Colors.White ? _whiteSprite : _blackSprite;
        _light.color = colorTag == Colors.White ? Color.white : Color.purple;
    }

    public override void OnDespawn() {
        StopAllCoroutines();
    }

    private void FixedUpdate() {
        // transform.up is the local up direction of the projectile, which is the direction it is facing
        // vector3.up is the global up direction, which is always (0, 1, 0)
        _rigidbody.MovePosition(transform.position + transform.up * SPEED * Time.fixedDeltaTime);
    }

    private IEnumerator HandleLifetime() {
        yield return new WaitForSeconds(LIFETIME);
        Release();
    }

    // private void OnTriggerEnter2D(Collider2D collision) {
    //     if (collision.gameObject.TryGetComponent<PlayerShip>(out _) ||
    //     collision.gameObject.TryGetComponent<EnemyShip>(out _)) {
    //         Destroy(gameObject);
    //     }
    // }
}