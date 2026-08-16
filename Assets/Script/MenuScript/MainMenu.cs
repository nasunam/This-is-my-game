using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject characterSelectPanel;
    private void Start()
    {
        // 确保初始状态
        ShowMainMenu();
    }
    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        characterSelectPanel.SetActive(false);
    }
    // 点击开始游戏,显示角色选择按钮，隐藏主菜单
    public void ShowCharacterSelect()
    {
        mainMenuPanel.SetActive(false);
        characterSelectPanel.SetActive(true);
    }
    // 退出游戏
    public void QuitGame()
    {
        Application.Quit();
    }
}
