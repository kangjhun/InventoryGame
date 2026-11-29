using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dragging_Item : MonoBehaviour
{
    [SerializeField] Image _icon;
    [SerializeField] TextMeshProUGUI _amount;
    public void Set_Info(bool isAct, Sprite icon, int amount)
    {
        gameObject.SetActive(isAct);
        _icon.sprite = icon;
        _amount.text = amount.ToString();
    }
}
