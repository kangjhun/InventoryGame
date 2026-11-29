using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class Inventory_Manager : MonoBehaviour
{
    [SerializeField] private GameObject _container;
    [SerializeField] private GameObject _craftingMenu;

    [SerializeField] private Transform _craftingGrid;
    [SerializeField] private Button _craftingButtonPrefab;
    [SerializeField] private Image _ingredientIconPrefab;

    [SerializeField] private Item_SO _coin;
    [SerializeField] private Item_SO _diamond;
    [SerializeField] private Item_SO _boots;
    [SerializeField] private Item_SO _heart;

    [Header("슬롯과 플레이어")]
    [SerializeField] private Transform _inventorySlotsParent;
    [SerializeField] private Transform _hotbarSlotsParent;
    [SerializeField] private Player_Survival _survival;

    private Slot[] _inventorySlots;
    private Slot[] _hotbarSlots;
    private int _selectedHotbarIndex;

    private readonly List<(Button button, Item_SO result, int coins, int diamonds)>
        _recipes = new();

    private void Awake()
    {
        _inventorySlots = _inventorySlotsParent.GetComponentsInChildren<Slot>(true);
        _hotbarSlots = _hotbarSlotsParent.GetComponentsInChildren<Slot>(true);
    }

    private void Update()
    {
        if (!_survival.Is_Running)
            return;

        if (Is_Open())
        {
            if (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.Escape))
                Set_Inventory_Open(false);

            return;
        }

        for (int i = 0; i < Mathf.Min(_hotbarSlots.Length, 9); i++)
        {
            KeyCode key = (KeyCode)((int)KeyCode.Alpha1 + i);
            if (Input.GetKeyDown(key))
                _selectedHotbarIndex = i;
        }

        if (Input.GetKeyDown(KeyCode.F) && _hotbarSlots.Length > 0)
        {
            Slot selected = _hotbarSlots[_selectedHotbarIndex];

            if (!selected._IsEmpty && _survival.Try_Apply_Item(selected._HeldedItem))
                Set_Remaining(selected, selected._ItemAmount - 1);
        }
    }

    public bool Try_Add_Material(Item_SO item)
    {
        if (item == null || !_survival.Is_Running)
            return false;

        Slot slot = Find_Receiving_Slot(_inventorySlots, item);
        if (slot == null)
            return false;

        slot.Set_Item(item, slot._ItemAmount + 1);
        return true;
    }

    private Slot Find_Receiving_Slot(Slot[] slots, Item_SO item)
    {
        Slot firstEmpty = null;
        int limit = Mathf.Max(1, item._maxStackSize);

        foreach (Slot slot in slots)
        {
            if (slot._IsEmpty)
            {
                if (firstEmpty == null)
                    firstEmpty = slot;
            }
            else if (slot._HeldedItem == item && slot._ItemAmount < limit)
            {
                return slot;
            }
        }

        return firstEmpty;
    }

    private int Count_Material(Item_SO item)
    {
        int total = 0;

        foreach (Slot slot in _inventorySlots)
        {
            if (slot._HeldedItem == item)
                total += slot._ItemAmount;
        }

        return total;
    }

    private void Set_Remaining(Slot slot, int remaining)
    {
        if (remaining == 0)
            slot.Clear_Slot();
        else
            slot.Set_Item(slot._HeldedItem, remaining);
    }

    private void Spend_Material(Item_SO item, int cost)
    {
        foreach (Slot slot in _inventorySlots)
        {
            if (slot._HeldedItem != item)
                continue;

            int spent = Mathf.Min(slot._ItemAmount, cost);
            Set_Remaining(slot, slot._ItemAmount - spent);
            cost -= spent;

            if (cost == 0)
                return;
        }
    }

    private bool Can_Craft(Item_SO result, int coins, int diamonds)
    {
        return _survival.Is_Running && Is_Crafting_Open() && Count_Material(_coin) >= coins && Count_Material(_diamond) >= diamonds && Find_Receiving_Slot(_hotbarSlots, result) != null;
    }

    private void Craft(Item_SO result, int coins, int diamonds)
    {
        if (!Can_Craft(result, coins, diamonds))
            return;

        Slot destination = Find_Receiving_Slot(_hotbarSlots, result);
        Spend_Material(_coin, coins);
        Spend_Material(_diamond, diamonds);
        destination.Set_Item(result, destination._ItemAmount + 1);
    }

    private void LateUpdate()
    {
        if (!Is_Crafting_Open())
            return;

        foreach (var recipe in _recipes)
        {
            recipe.button.interactable = Can_Craft(recipe.result, recipe.coins, recipe.diamonds);
        }
    }

    private void Start()
    {
        Populate_CraftingGrid();
    }

    private void Populate_CraftingGrid()
    {
        Create_Crafting_Button(_boots, coinCost: 2, diamondCost: 3);
        Create_Crafting_Button(_heart, coinCost: 3, diamondCost: 4);
    }

    private void Create_Crafting_Button(Item_SO result, int coinCost, int diamondCost)
    {
        Button button = Instantiate(_craftingButtonPrefab,_craftingGrid,false);
        Image resultIcon = button.transform.Find("Image - Icon").GetComponent<Image>();
        TMP_Text resultCount = button.transform.Find("Text (TMP) - Count").GetComponent<TMP_Text>();
        Transform recipeGrid = button.transform.Find("Grid - Recipe");

        resultIcon.sprite = result._icon;
        resultCount.text = "x1";

        Create_Ingredient_Icon(recipeGrid, _coin, coinCost);
        Create_Ingredient_Icon(recipeGrid, _diamond, diamondCost);
        button.interactable = false;
        _recipes.Add((button, result, coinCost, diamondCost));
        button.onClick.AddListener(() => Craft(result, coinCost, diamondCost));
    }

    private void Create_Ingredient_Icon(Transform parent, Item_SO item, int count)
    {
        Image icon = Instantiate(_ingredientIconPrefab, parent, false);
        icon.sprite = item._icon;
        icon.GetComponentInChildren<TMP_Text>(true).text = $"x{count}";
    }

    public bool Is_Open()
    {
        return _container.activeSelf;
    }

    public bool Is_Crafting_Open()
    {
        return _container.activeSelf && _craftingMenu.activeSelf;
    }

    public void Set_Inventory_Open(bool isOpen, bool showCrafting = false)
    {
        _craftingMenu.SetActive(isOpen && showCrafting);
        _container.SetActive(isOpen);
        Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isOpen;    
    }
}
