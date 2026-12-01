using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {
    public readonly Vector3 ENEMY_SPAWN_POS = new(0, 3.4f, 0);
    public const string GAME_OVER_SCENE = "GameOverScene";

    public static GameManager Instance { get; private set; }

    // [SerializeField] private PlayerShip _playerShipPrefab;
    [SerializeField] private EnemyShip _enemyShipPrefab;

    [SerializeField] private EnemyData[] _enemyDatas;

    [SerializeField] private PlayerStats _playerStats;

    public static event Action<int> OnMegaBomb = delegate { };
    public static event Action OnGameOver = delegate { };
    public static event Action<int> OnScoreChanged = delegate { };

    private bool _gameOver = false;
    private int _score = 0;
    private int _enemySpawnTimeout = 3;

    private (int Count, EnemyType Type) _combo = (0, EnemyType.White);

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy() {
        if (Instance == this) Instance = null;
    }

    private void OnEnable() => PlayerShip.OnPlayerDied += InvokeGameOver;
    private void OnDisable() => PlayerShip.OnPlayerDied -= InvokeGameOver;

    private void Start() {
        StartCoroutine(SpawnEnemies());
    }

    private IEnumerator SpawnEnemies() {
        while (!_gameOver) {
            var randomEnemyData = _enemyDatas[UnityEngine.Random.Range(0, _enemyDatas.Length)];

            var randomPosition = ENEMY_SPAWN_POS + new Vector3(UnityEngine.Random.Range(-7f, 7f), 0, 0);

            var enemy = Instantiate(_enemyShipPrefab, randomPosition, _enemyShipPrefab.transform.rotation);
            enemy.Initialize(randomEnemyData);

            yield return new WaitForSeconds(_enemySpawnTimeout);
        }
    }

    public void InvokeMegaBomb(int energy) {
        OnMegaBomb.Invoke(energy / 4);
    }

    public void InvokeGameOver() {
        if (_gameOver) {
            return;
        }
        _gameOver = true;
        OnGameOver.Invoke();
        _playerStats.score = _score;
        StartCoroutine(LoadGameOverNextFrame());
    }

    // load scene inside a coroutine because unity is a great engine and for some reason it will shit itself and crash if called normally
    // i spent 35 minutes figuring this bullshit out. i looooooved every second! :)
    private IEnumerator LoadGameOverNextFrame() {
        yield return null;
        SceneManager.LoadScene(GAME_OVER_SCENE);
    }

    public void OnEnemyDeath(EnemyData enemyData) {
        if (enemyData.enemyType == _combo.Type) {
            _combo.Count++;
        } else {
            _combo.Count = 1;
            _combo.Type = enemyData.enemyType;
        }

        _score += 100 * _combo.Count * enemyData.hp;
        OnScoreChanged.Invoke(_score);

        if (_score >= 5_000) {
            _enemySpawnTimeout = 2;
        } else if (_score >= 10_000) {
            // TODO: too complex, maybe do this later
            // you'd only have to stop the spawn coroutine and do enemy data shenanigans
        }
    }
}