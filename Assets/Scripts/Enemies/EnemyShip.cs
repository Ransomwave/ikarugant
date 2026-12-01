using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyShip : MonoBehaviour {
    private static readonly WaitForSeconds _shootDebounce = new(2f);
    private const string ENEMY_PROJECTILES_LAYER = "EnemyProjectile";

    [SerializeField] private EnemyData _enemyData;

    [SerializeField] private Sprite _whiteSprite;
    [SerializeField] private Sprite _blackSprite;

    [SerializeField] private Transform[] _projectileSpawnPoints;
    [SerializeField] private Projectile _projectilePrefab;

    [SerializeField] private ParticleSystem _explosionPrefab;

    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;

    private int _hp = 1;

    private void Awake() {
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start() {
        StartCoroutine(Shoot());
    }

    private void OnEnable() {
        GameManager.OnMegaBomb += HandleMegaBomb;
    }

    private void OnDisable() {
        GameManager.OnMegaBomb -= HandleMegaBomb;
    }

    public void Initialize(EnemyData enemyData) {
        _enemyData = enemyData;
        _hp = _enemyData.hp;

        if (_enemyData.enemyType == EnemyType.White) {
            _spriteRenderer.sprite = _whiteSprite;
        } else if (_enemyData.enemyType == EnemyType.Black) {
            _spriteRenderer.sprite = _blackSprite;
        }

        tag = _enemyData.enemyType == EnemyType.White ? Colors.White : Colors.Black;
    }

    private void HandleMegaBomb(int energy) {
        TakeDamage(energy);
    }

    private IEnumerator Shoot() {
        while (true) {
            foreach (var muzzle in _projectileSpawnPoints) {
                // var projectile = Instantiate(_projectilePrefab, muzzle.position, muzzle.rotation);
                var projectile = PoolManager.Spawn(_projectilePrefab, muzzle.position, muzzle.rotation);
                projectile.Initialize(tag, LayerMask.NameToLayer(ENEMY_PROJECTILES_LAYER)); // shoot the same color as the enemy ship
            }
            yield return _shootDebounce;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        // if (collision.gameObject.layer != LayerMask.NameToLayer(ENEMY_PROJECTILES_LAYER)) {
        if (collision.TryGetComponent<Projectile>(out var projectile)) {
            projectile.Release();
        }
        // }

        if (collision.CompareTag(tag)) return;

        TakeDamage(1);
    }

    private void TakeDamage(int amount) {
        _hp -= amount;

        if (_hp <= 0) {
            Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject); // `this` referers to the script, we need to access the GameObject to destroy the whole enemy ship
            GameManager.Instance.OnEnemyDeath(_enemyData);
        }
    }
}