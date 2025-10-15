using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    [FormerlySerializedAs("initialGameSpeed")]
    public float InitialGameSpeed = 5f;
    [FormerlySerializedAs("gameSpeedIncrease")]
    //public float GameSpeedIncrease = 0.1f;
    public float GameSpeedIncrease = 0.1f;
    public float GameSpeed { get; private set; }

    [FormerlySerializedAs("scoreText")]
    [SerializeField] private TextMeshProUGUI ScoreText;
    [FormerlySerializedAs("hiscoreText")]
    [SerializeField] private TextMeshProUGUI HiscoreText;
    [SerializeField] private TextMeshProUGUI Coin;
    [SerializeField] private TextMeshProUGUI Hicoin;
    [SerializeField] private TextMeshProUGUI Lives;
    
    public PlayerAgent Player { get; private set; }
    public Spawner Spawner { get; private set; }

    public float Score { get; private set; }
    private float _coin;
    private float _hiScore;
    private float _hiCoin;

    private void Start()
    {
        Player = GetComponentInChildren<PlayerAgent>();
        Spawner = GetComponentInChildren<Spawner>();
        Debug.Log("Start");

        //cancella gli score precedenti
        _hiScore = 0;
        _hiCoin = 0;
    }

    public void close()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    public void NewGame()
    {
        var obstacles = Spawner.GetComponentsInChildren<Obstacle>();
        foreach (var obstacle in obstacles)
        {
            Destroy(obstacle.gameObject);
        }

        Score = 0f;
        _coin = 0f;
        GameSpeed = InitialGameSpeed;
        enabled = true;
        Spawner.gameObject.SetActive(true);

        Spawner.ResetNonRandom();

        UpdateHiscore();
    }

    public void GameOver()
    {
        GameSpeed = 0f;
        enabled = false;
        _coin = 0;
        Spawner.gameObject.SetActive(false);

        UpdateHiscore();
    }

    private void Update()
    {
        _coin = Player.get_coin();
        GameSpeed += (Config.Instance.EnableSpeedIncrease ? GameSpeedIncrease : 0) * Time.deltaTime;
        Score += GameSpeed * Time.deltaTime;
        ScoreText.text = Mathf.FloorToInt(Score).ToString("D5");
        Coin.text = Mathf.FloorToInt(_coin).ToString("D5");
        if (Input.GetButton("End"))
        {
            // Chiudi il gioco
            Debug.Log("chiudi gioco");
            Application.Quit();
        }

        Lives.text = Player.Lives.ToString();

    }

    private void UpdateHiscore()
    {
        _coin = Player.get_coin();
        Player.reset_coin();

        if (Score > _hiScore)
        {
            _hiScore = Score;
        }

        if (_coin > _hiCoin)
        {
            _hiCoin = _coin;
        }

        HiscoreText.text = Mathf.FloorToInt(_hiScore).ToString("D5");
        Hicoin.text = Mathf.FloorToInt(_hiCoin).ToString("D5");
    }

    public Obstacle GetNearestObstacleFromPlayer(bool coinOnly)
    {
        Obstacle selectedObstacle = null;
        float minDistance = Single.PositiveInfinity;
        //gli ostacoli sono filgi di spowner che è figlio di game manager
        Obstacle[] obstacles = Spawner.GetComponentsInChildren<Obstacle>();
        foreach (var obstacle in obstacles)
        {
            if ((coinOnly && obstacle.name == "Coin(Clone)") || (!coinOnly && obstacle.name != "Coin(Clone)"))
            {
                obstacle.GetComponent<Renderer>().material.color = Color.white;
                var distance = obstacle.transform.position.x - Player.transform.position.x;
                if (distance > 0 && distance < minDistance)
                {
                    selectedObstacle = obstacle;
                    minDistance = distance;
                }
            }
        }
        if (selectedObstacle != null)
        {
            selectedObstacle.GetComponent<Renderer>().material.color = coinOnly ? Color.green : Color.red;
        }

        return selectedObstacle;
    }

}
