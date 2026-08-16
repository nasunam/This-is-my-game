using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }
    [SerializeField] private GameObject gameOverPenel;
    [SerializeField] private TextMeshProUGUI survivalTimeText;
    [SerializeField] private TextMeshProUGUI killCountText;
    private bool isGameOver = false;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;  // 避免新对象执行后续代码
        }
        // 初始化：确保面板一开始是隐藏的
        if (gameOverPenel != null)
            gameOverPenel.SetActive(false);
    }
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
    private void Update()
    {
        if (!isGameOver)
            GameSessionData.Instance.survivalTime += Time.deltaTime;
    }
    public void AddKill()
    {
        GameSessionData.Instance.killCount++;
    }
    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f; // 暂停游戏
        // 更新计分板文本
        float time = GameSessionData.Instance.survivalTime;
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        survivalTimeText.text = $"存活时间：{minutes:00}:{seconds:00}";
        killCountText.text = $"击杀数：{GameSessionData.Instance.killCount}";
        gameOverPenel.SetActive(true);
    }
    // 重新开始
    public void RestartGame()
    {
        Time.timeScale = 1f;
        GameSessionData.Instance.ResetData();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    // 返回主菜单
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
