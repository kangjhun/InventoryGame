using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public bool _isHovering;
    public Image _iconImage;
    public TextMeshProUGUI _amountText;
    private Item_SO _heldedItem;
    public Item_SO _HeldedItem => _heldedItem;
    //슬롯에 새로운 아이템과 수량을 설정
    public void Set_Item(Item_SO item, int amount = 1)
    {
        _heldedItem = item;
        _itemAmount = amount;

        Update_SlotUI();
    }
    //슬롯 UI 갱신 
    //아이템 존재 여부에 따라 UI를 갱신
    protected virtual void Update_SlotUI()
    {
        if(_heldedItem != null)
        {
            _iconImage.enabled = true;
            _iconImage.sprite = _heldedItem._icon;
            _amountText.text = _itemAmount.ToString();
        }
        else
        {
            _iconImage.enabled = false;
            _amountText.text = "";
        }
    }

    private int _itemAmount;
    public int _ItemAmount => _itemAmount;
    public bool _IsEmpty => _itemAmount <= 0;
    //지정한 개수만큼 아이템 수량을 차감.
    // 0 이하가 되면 슬롯 초기화
    public int Remove_Amount(int amountToRemove)
    {
        if (amountToRemove <= 0)
            return _itemAmount;

        _itemAmount -= amountToRemove;

        if (_itemAmount <= 0)
            Clear_Slot();
        else
            Update_SlotUI();
            return _itemAmount;
    }
    //슬롯을 비우고 UI 갱신
    public void Clear_Slot()
    {
        _heldedItem = null;
        _itemAmount = 0;
        Update_SlotUI();
    }
    //슬롯에 아이템이 등록되어 있는지 체크
    public bool Has_Item()
    {
        return _heldedItem != null;
    }
    //마우스 커서가 슬롯 영역에 들어왔을 때 호출
    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHovering = true;
    }
    //마우스 커서가 슬롯 영역을 벗어났을 때 호출
    public void OnPointerExit(PointerEventData eventData) { _isHovering = false; }
}
