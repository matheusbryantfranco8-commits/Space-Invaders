using UnityEngine;
using UnityEngine.UI;

public class VIdasUI : MonoBehaviour
{
    public Text textoVidas;
    public Transform containerIcones;
    public GameObject iconePrefab;
    EntityStats stats;
    int shown = -1;

    void Start()
    {
        if (textoVidas) textoVidas.gameObject.SetActive(false);
        stats = GameObject.FindGameObjectWithTag("EntityStats").GetComponent<EntityStats>();
        Refresh();
    }

    void LateUpdate() => Refresh();

    void Refresh()
    {
        int lives = Mathf.Max(0, Mathf.CeilToInt(stats.hp));
        if (shown == lives) return;
        shown = lives;
        for (int i = containerIcones.childCount - 1; i >= lives; i--)
        {
            GameObject icon = containerIcones.GetChild(i).gameObject;
            icon.SetActive(false);
            Destroy(icon);
        }
        for (int i = containerIcones.childCount; i < lives; i++)
            Instantiate(iconePrefab, containerIcones, false);
    }
}
