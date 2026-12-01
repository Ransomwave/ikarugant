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

    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;

    private float _hp = 1f;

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

        if (_enemyData.enemyType == EnemyData.EnemyType.White) {
            _spriteRenderer.sprite = _whiteSprite;
        } else if (_enemyData.enemyType == EnemyData.EnemyType.Black) {
            _spriteRenderer.sprite = _blackSprite;
        }

        tag = _enemyData.enemyType == EnemyData.EnemyType.White ? Colors.White : Colors.Black;
    }

    private void HandleMegaBomb(int energy) {
        TakeDamage(energy);
    }

    private IEnumerator Shoot() {
        while (true) {
            foreach (var muzzle in _projectileSpawnPoints) {
                var projectile = Instantiate(_projectilePrefab, muzzle.position, muzzle.rotation);
                projectile.tag = tag; // shoot the same color as the enemy ship
                projectile.transform.rotation = muzzle.rotation; // set the rotation of the projectile to match the muzzle
                projectile.gameObject.layer = LayerMask.NameToLayer(ENEMY_PROJECTILES_LAYER);
                projectile.gameObject.SetActive(true);
            }
            yield return _shootDebounce;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        // if (collision.gameObject.layer != LayerMask.NameToLayer(ENEMY_PROJECTILES_LAYER)) {
        if (collision.TryGetComponent<Projectile>(out var projectile)) {
            Destroy(projectile.gameObject);
        }
        // }

        if (collision.CompareTag(tag)) return;

        TakeDamage(1);
    }

    private void TakeDamage(float amount) {
        _hp -= amount;

        if (_hp <= 0) {
            Destroy(gameObject); // `this` referers to the script, we need to access the GameObject to destroy the whole enemy ship
            GameManager.Instance.OnEnemyDeath();
        }
    }
}