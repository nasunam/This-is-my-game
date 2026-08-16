using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class CharacterSelectUI : MonoBehaviour
{
    [SerializeField] private CharacterData[] characterList;
    [SerializeField] private Button[] characterButtons;
    [SerializeField] private Button StartGameButton;
    [SerializeField] private Image backgroundImage;
    private int selectedIndex = -1;
    void Start()
    {
        for (int i = 0; i < characterButtons.Length; i++)
        {
            int index = i;
            characterButtons[i].onClick.AddListener(() => SelectCharacter(index));
        }
        if (backgroundImage != null)
        {
            backgroundImage.sprite = null;
            backgroundImage.color = new Color(1, 1, 1, 0); // 透明
        }
        StartGameButton.onClick.AddListener(StartGame);
        UpdateStartButtonState();
    }
    void SelectCharacter(int index)
    {
        if (characterList[index] == null) return;
        selectedIndex = index;
        Debug.Log($"Selected: {characterList[index].name}");
        GameSettings.selectedCharacter = characterList[index];
        // 更新背景图片：有图则显示，无图则透明
        if (backgroundImage != null)
        {
            Sprite bgSprite = characterList[index].characterBackground;
            if (bgSprite != null)
            {
                backgroundImage.sprite = bgSprite;
                backgroundImage.color = Color.white;  // 有图时才设白色（图片的alpha会正常显示）
            }
            else
            {
                backgroundImage.sprite = null;       // 清除Sprite
                backgroundImage.color = new Color(1, 1, 1, 0); // 全透明
            }
        }
        UpdateStartButtonState();
    }
    public void UpdateStartButtonState()
    {
        StartGameButton.interactable = selectedIndex >= 0;
    }
    public void StartGame()
    {
        if (GameSettings.selectedCharacter == null) return;
        // 重置本局数据
        if (GameSessionData.Instance != null)
            GameSessionData.Instance.ResetData();
        Time.timeScale = 1f; // 确保恢复正常
        SceneManager.LoadScene("Game");
    }
}