using UnityEngine;

public class Crafting_Station : MonoBehaviour,IInteractable
{
    [SerializeField] private Inventory_Manager _inventoryManager;
    public void Interact()
    {
        bool shouldOpen = !_inventoryManager.Is_Crafting_Open();
        _inventoryManager.Set_Inventory_Open(shouldOpen, showCrafting: shouldOpen);
    }
    
}
