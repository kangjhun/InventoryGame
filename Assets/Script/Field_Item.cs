using UnityEngine;

public class Field_Item : MonoBehaviour, IInteractable
{
    [SerializeField] private Item_SO _item;
    [SerializeField] private Transform _visual;

    private Inventory_Manager _inventory;
    private Player_Survival _survival;
    private bool _collected;

    public void Initialize(Inventory_Manager inventory, Player_Survival survival)
    {
        _inventory = inventory;
        _survival = survival;
        Destroy(gameObject, 10f);
    }

    private void Update()
    {
        if (_visual != null)
            _visual.Rotate(0f, 90f * Time.deltaTime, 0f);
    }

    public void Interact()
    {
        if (_collected || _survival == null || !_survival.Is_Running || _inventory.Is_Open())
            return;

        bool collected;

        if (_survival.Is_Effect_Item(_item))
            collected = _survival.Try_Apply_Item(_item);
        else
            collected = _inventory.Try_Add_Material(_item);

        if (!collected)
            return;

        _collected = true;
        Destroy(gameObject);
    }
}