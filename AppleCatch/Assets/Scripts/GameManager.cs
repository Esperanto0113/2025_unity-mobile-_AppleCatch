using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI bestscoreText;

    public float time = 30.0f;
    int point = 0;
    int BonusCount;

    GameObject generator;
    public GameObject restart, quit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        generator = GameObject.Find("ItemGenerator");
        restart.SetActive(false);
        quit.SetActive(false);
        bestscoreText.enabled = false;
        BonusCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        time -= Time.deltaTime;

        if (time < 0)
        {
            time = 0;
            generator.GetComponent<ItemGnerator>().SetParamters(10000.0f, 0, 0);
        }
        else if (time >= 0 && time < 5)
        {
            generator.GetComponent<ItemGnerator>().SetParamters(0.9f, -0.04f, 3);
        }
        else if (time >= 5 && time < 10)
        {
            generator.GetComponent<ItemGnerator>().SetParamters(0.4f, -0.06f, 6);
        }
        else if (time >= 10 && time < 20)
        {
            generator.GetComponent<ItemGnerator>().SetParamters(0.7f, -0.04f, 4);
        }
        else if (time >= 20 && time <= 30)
        {
            generator.GetComponent<ItemGnerator>().SetParamters(1.0f, -0.03f, 2);
        }
        else if (time > 30)
        {
            float RanSpawn = Random.Range(0.1f, 1.5f);
            float RanSpeed = Random.Range(-0.0f, 0);
            int RanChance = Random.Range(0, 8);
            generator.GetComponent<ItemGnerator>().SetParamters(RanSpawn, RanSpeed, RanChance);
        }
        if(time == 0){
            restart.SetActive(true);
            quit.SetActive(true);
            BestPoint();
        }

        timeText.text = time.ToString("F1");
        scoreText.text = point.ToString() + "points";
    }

    public void GetApple(){
        point += 100;
        BonusCount += 1;
    }

    public void GetBomb()
    {
        point /= 2;
        BonusCount = 0;
    }
    
    public void GetBanana()
    {
        point += 700;
        BonusCount += 2;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    public void BestPoint()
    {
        int bestscore = PlayerPrefs.GetInt("BestScore", 0);
        if (point > bestscore)
        {
            bestscore = point;
            PlayerPrefs.SetInt("BestScore", bestscore);
        }
        bestscoreText.text = "Best Score : " + (int)bestscore;
        bestscoreText.enabled = true;
    }

    public void BonusTime()
    {
        if (BonusCount >= 5 && time > 0)
        {
            time += 2.0f;
            BonusCount = 0;
        }
    }
}
