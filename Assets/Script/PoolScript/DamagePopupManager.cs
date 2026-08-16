using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePopupManager : MonoBehaviour
{
    public static DamagePopupManager Instance { get; private set; }
    [SerializeField] private DamagePopup popupPrefab;
    [SerializeField] private int initialSize = 20;
    private Queue<DamagePopup> pool = new Queue<DamagePopup>();
    private Camera mainCam;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        mainCam = Camera.main;
        for (int i = 0; i < initialSize; i++)
        {
            CreateNewPopup();
        }
    }
    private void CreateNewPopup()
    {
        DamagePopup popup = Instantiate(popupPrefab, transform);
        popup.gameObject.SetActive(false);
        pool.Enqueue(popup);
    }
    public void SpawnPopup(Vector3 worldPos, float damage)
    {
        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return;
        Vector3 screenPos = mainCam.WorldToScreenPoint(worldPos);
        if (pool.Count == 0) CreateNewPopup();
        DamagePopup popup = pool.Dequeue();
        popup.transform.SetParent(transform, false);
        popup.Show(screenPos, damage);
    }
    public void ReturnPopup(DamagePopup popup)
    {
        pool.Enqueue(popup);
    }
}
