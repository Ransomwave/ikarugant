using TMPro;
using UnityEngine;

public class ScoreHandler : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI _scoreText;

    private void OnEnable() {
        GameManager.OnScoreChanged += OnScoreChangedHandler;
    }

    private void OnDisable() {
        GameManager.OnScoreChanged -= OnScoreChangedHandler;
    }

    private void OnScoreChangedHandler(int newScore) {
        print("score changed");
        _scoreText.text = $"Score: {newScore}";
    }
}