using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject enemy;
    public Transform spawnPoint;
    public float maxSpawnPointX;
    public GameObject menuPanel;
    int score = 0;
    int highscore = 0;
    public TextMeshProUGUI highscoreTxt;
    public TextMeshProUGUI scoreTxt;

    bool gameStarted = false;

    public static GameManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        if(PlayerPrefs.HasKey("highscore"))
        {
            highscore = PlayerPrefs.GetInt("highscore");
            highscoreTxt.text = $"High Score: {highscore}";
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.anyKeyDown && !gameStarted)
        {
            menuPanel.SetActive(false);

            scoreTxt.gameObject.SetActive(true);

            StartCoroutine(SpawnEnemies());
            gameStarted = true;
        }
    }

    IEnumerator SpawnEnemies()
    {
        while(true)
        {
            yield return new WaitForSeconds(0.8f);
            Spawn();
        }
    }

    public void Spawn()
    {
        float randomSpawnX = Random.Range(-maxSpawnPointX, maxSpawnPointX);

        Vector3 enemySpawnPos = spawnPoint.transform.position;
        enemySpawnPos.x = randomSpawnX;

        Instantiate(enemy, enemySpawnPos, Quaternion.Euler(new Vector3(0, -180, 0)));
    }

    public void Restart()
    {
        if(score > highscore)
        {
            highscore = score;

            PlayerPrefs.SetInt("highscore", highscore);
        }
        SceneManager.LoadScene(0);
    }

    public void ScoreUp()
    {
        score++;
        scoreTxt.text = score.ToString();
    }
}
