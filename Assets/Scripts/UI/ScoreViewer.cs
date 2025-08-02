using TMPro;
using UnityEngine;

public class ScoreViewer : MonoBehaviour
{
    [SerializeField] private ScoreCounter _scoreCounter;
    [SerializeField] private TextMeshProUGUI _text;

    private void OnEnable()
    {
        _scoreCounter.Changed += UpdateSocre;

        UpdateSocre(_scoreCounter.Score);
    }

    private void OnDisable()
    {
        _scoreCounter.Changed -= UpdateSocre;
    }

    private void UpdateSocre(int score)
    {
        _text.text = score.ToString();
    }
}