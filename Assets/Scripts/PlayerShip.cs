using UnityEditor.MPE;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerShip : MonoBehaviour {
    [SerializeField] private InputActionReference _inputMoveRef;
    private InputAction _inputMove;
    private Vector2 _inputMovement;

    [SerializeField] private InputActionReference _inputCanviarColorRef;

    // Projectiles
    [SerializeField] private InputActionReference _inputShootRef;
    [SerializeField] private Projectile _projectilePrefab;
    [SerializeField] private Transform[] _projectileSpawnPoints;

    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;

    [SerializeField] private Sprite _spriteBlanc;
    [SerializeField] private Sprite _spriteNegre;

    [SerializeField] private float _speed = 3f;

    private const string PLAYER_PROJECTILES_LAYER = "PlayerProjectile";

    private int _energy = 0;
    private bool _currentColor = true; // true=white, false=black

    private void Shoot(InputAction.CallbackContext context) {
        foreach (var muzzle in _projectileSpawnPoints) {
            var projectile = Instantiate(_projectilePrefab, muzzle.position, muzzle.rotation);
            projectile.tag = _currentColor ? "White" : "Black"; // set the tag before it's enabled
            projectile.gameObject.layer = LayerMask.NameToLayer(PLAYER_PROJECTILES_LAYER);
            projectile.gameObject.SetActive(true);
        }
    }

    private void SwitchColor(InputAction.CallbackContext context) {
        _currentColor = !_currentColor;
        _spriteRenderer.sprite = _currentColor ? _spriteBlanc : _spriteNegre;

        if (_energy >= 4) {
            GameManager.Instance.InvokeMegaBomb(_energy);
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
        _inputShootRef.action.performed += Shoot;
        _inputCanviarColorRef.action.performed += SwitchColor;
    }

    private void OnDisable() {
        _inputShootRef.action.performed -= Shoot;
        _inputCanviarColorRef.action.performed -= SwitchColor;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        // if (collision.gameObject.layer != LayerMask.NameToLayer(PLAYER_PROJECTILES_LAYER)) {
        if (collision.TryGetComponent<Projectile>(out var projectile)) {
            Destroy(projectile.gameObject);
        }
        // }

        if (collision.CompareTag(_currentColor ? "White" : "Black")) {
            _energy++;
        } else {
            print($"PlayerShip collided with {collision.gameObject.name} on layer {LayerMask.LayerToName(collision.gameObject.layer)}");
            print($"Died because tag {collision.gameObject.tag} is not the same as {tag}");
            GameManager.Instance.InvokeGameOver();
            Destroy(gameObject);
        }
    }
}
