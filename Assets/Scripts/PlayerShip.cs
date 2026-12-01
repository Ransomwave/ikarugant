using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerShip : MonoBehaviour {
    private const string PLAYER_PROJECTILES_LAYER = "PlayerProjectile";
    private const float SHOOT_DELAY = .5f;

    [SerializeField] private InputActionReference _inputMoveRef;
    private InputAction _inputMove;
    private Vector2 _inputMovement;

    [SerializeField] private InputActionReference _inputCanviarColorRef;

    [SerializeField] private ParticleSystem _explosionPrefab;
    [SerializeField] private PointEffector2D _bombEffectorPrefab;

    // Projectiles
    [SerializeField] private InputActionReference _inputShootRef;
    [SerializeField] private Projectile _projectilePrefab;
    [SerializeField] private Transform[] _projectileSpawnPoints;

    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;

    [SerializeField] private Sprite _spriteBlanc;
    [SerializeField] private Sprite _spriteNegre;

    [SerializeField] private float _speed = 3f;

    private int _energy = 0;
    private bool _currentColor = true; // true=white, false=black

    private Coroutine _shootRoutine;

    public static event Action OnPlayerDied = delegate { };

    private IEnumerator Shoot() {
        while (true) {
            foreach (var muzzle in _projectileSpawnPoints) {
                // var projectile = Instantiate(_projectilePrefab, muzzle.position, muzzle.rotation);
                var projectile = PoolManager.Spawn(_projectilePrefab, muzzle.position, muzzle.rotation);
                projectile.Initialize(_currentColor ? Colors.White : Colors.Black, LayerMask.NameToLayer(PLAYER_PROJECTILES_LAYER));

            }
            yield return new WaitForSeconds(SHOOT_DELAY);
        }
    }

    private void StartShooting(InputAction.CallbackContext context) {
        _shootRoutine = StartCoroutine(Shoot());
    }

    private void StopShooting(InputAction.CallbackContext context) {
        if (_shootRoutine == null) return;
        StopCoroutine(_shootRoutine);
        _shootRoutine = null;
    }

    private void SwitchColor(InputAction.CallbackContext context) {
        _currentColor = !_currentColor;
        _spriteRenderer.sprite = _currentColor ? _spriteBlanc : _spriteNegre;

        if (_energy >= 4) {
            GameManager.Instance.InvokeMegaBomb(_energy);

            var bombEffector = Instantiate(_bombEffectorPrefab, transform.position, Quaternion.identity);
            Destroy(bombEffector.gameObject, .5f);
        }
    }

    private void Awake() {
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        _inputMove = _inputMoveRef.action;
    }

    private void Update() {
        _inputMovement = _inputMove.ReadValue<Vector2>();
    }

    private void FixedUpdate() {
        Vector3 deltaMovement = _inputMovement * _speed * Time.deltaTime;
        _rigidbody.MovePosition(transform.position + deltaMovement);
    }

    private void OnEnable() {
        // _inputShootRef.action.performed += Shoot;
        _inputShootRef.action.started += StartShooting;
        _inputShootRef.action.canceled += StopShooting;
        _inputCanviarColorRef.action.performed += SwitchColor;
    }

    private void OnDisable() {
        // _inputShootRef.action.performed -= Shoot;
        _inputShootRef.action.started -= StartShooting;
        _inputShootRef.action.canceled -= StopShooting;
        _inputCanviarColorRef.action.performed -= SwitchColor;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        // if (collision.gameObject.layer != LayerMask.NameToLayer(PLAYER_PROJECTILES_LAYER)) {
        if (collision.TryGetComponent<Projectile>(out var projectile)) {
            projectile.Release();
        }
        // }

        if (collision.CompareTag(_currentColor ? "White" : "Black")) {
            _energy++;
        } else {
            print($"PlayerShip collided with {collision.gameObject.name} on layer {LayerMask.LayerToName(collision.gameObject.layer)}");
            print($"Died because tag {collision.gameObject.tag} is not the same as {tag}");
            OnPlayerDied.Invoke();
            Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
