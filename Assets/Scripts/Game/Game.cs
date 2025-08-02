using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private StartScreen _startScreen;
    [SerializeField] private GameOverScreen _gameOverScreen;
    [SerializeField] private Ground _ground;
    [SerializeField] private EnemySpawner _enemySpawner;
    [SerializeField] private BulletSpawner _bulletSpawner;

    private void Start()
    {
        Time.timeScale = 0;
        _startScreen.Open();
        _gameOverScreen.Close();
        _player.StopMove();
    }

    private void OnEnable()
    {
        _player.GameOver += OnGameOver;
        _startScreen.StartButtonClicked += OnPlayButtonClick;
        _gameOverScreen.RestartButtonClicked += OnRestartButtonClick;
    }

    private void OnDisable()
    {
        _player.GameOver -= OnGameOver;
        _startScreen.StartButtonClicked -= OnPlayButtonClick;
        _gameOverScreen.RestartButtonClicked -= OnRestartButtonClick;
    }

    private void OnGameOver()
    {
        Time.timeScale = 0;
        _player.StopMove();
        _gameOverScreen.Open();
        _ground.StopAnimation();
        _enemySpawner.StopSpawning();
    }

    private void OnPlayButtonClick()
    {
        Time.timeScale = 1;
        _startScreen.Close();
        _player.StartMove();
        _ground.StartAnimation();
        _enemySpawner.StartSpawning();
    }

    private void OnRestartButtonClick()
    {
        _gameOverScreen.Close();
        Reset();
        _player.StartMove();
        _ground.StartAnimation();
        _enemySpawner.StartSpawning();
    }

    private void Reset()
    {
        Time.timeScale = 1;
        _player.Reset();
        _enemySpawner.Reset();
        _bulletSpawner.Reset();
    }
}