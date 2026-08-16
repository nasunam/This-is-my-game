using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class UpgradeOptionUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descText;
    private UpgradeData currentData;
    private System.Action<UpgradeData> onSelected;
    public void Setup(UpgradeData data, System.Action<UpgradeData> callback)
    {
        currentData = data;
        onSelected = callback;
        if (iconImage) iconImage.sprite = data.icon;
        if (nameText) nameText.text = data.upgradeName;
        if (descText) descText.text = data.description;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        onSelected?.Invoke(currentData);
    }
}
