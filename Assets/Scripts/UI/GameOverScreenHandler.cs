using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverScreenHandler : MonoBehaviour {
    public const string MAIN_SCENE = "MainScene";

    [SerializeField] private PlayerStats _playerStats;

    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private Button _tryAgainButton;

    private void Start() {
        _scoreText.text = $"Score: {_playerStats.score}";
        _tryAgainButton.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked() {
        SceneManager.LoadScene(MAIN_SCENE);
    }

    private void OnDisable() {
        _tryAgainButton.onClick.RemoveAllListeners();
    }
}