using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Player_Survival : MonoBehaviour
{
    [SerializeField] private Item_SO _heart;
    [SerializeField] private Item_SO _boots;
    [SerializeField] private FPSCameraController _movement;
    [SerializeField] private Interactor _interactor;
    [SerializeField] private Inventory_Manager _inventory;

    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private TMP_Text _timeText;
    [SerializeField] private TMP_Text _resultText;

    private const int MaxHealth = 10;
    private const int RoundDuration = 15;

    private Dictionary<Item_SO, Func<bool>> _itemEffects;
    private int _health = MaxHealth;
    private int _processedSeconds;
    private float _elapsed;

    public bool Is_Running { get; private set; } = true;

    private void Awake()
    {
        _itemEffects = new Dictionary<Item_SO, Func<bool>>
        {
            { _heart, Try_Heal },
            { _boots, Activate_Boots }
        };
    }

    private void Start()
    {
        _resultText.text = "";
        Update_Hud();
    }

    private void Update()
    {
        if (!Is_Running)
            return;

        _elapsed = Mathf.Min(_elapsed + Time.deltaTime, RoundDuration);
        int wholeSeconds = Mathf.FloorToInt(_elapsed);

        while (_processedSeconds < wholeSeconds && _health > 0)
        {
            _processedSeconds++;
            _health--;
        }

        Update_Hud();

        if (_health <= 0)
            End_Round("Game Over");
        else if (_elapsed >= RoundDuration)
            End_Round("You Survived!");
    }

    public bool Try_Apply_Item(Item_SO item)
    {
        return Is_Running
            && item != null
            && _itemEffects.TryGetValue(item, out var applyEffect)
            && applyEffect();
    }

    private bool Try_Heal()
    {
        if (_health >= MaxHealth)
            return false;

        _health = Mathf.Min(MaxHealth, _health + 3);
        Update_Hud();
        return true;
    }

    private bool Activate_Boots()
    {
        _movement.Apply_Speed_Boost(5f);
        return true;
    }

    private void Update_Hud()
    {
        _healthText.text = $"HP {_health} / {MaxHealth}";
        _timeText.text = $"Time {Mathf.CeilToInt(RoundDuration - _elapsed)}s";
    }

    private void End_Round(string message)
    {
        Is_Running = false;
        _resultText.text = message;

        _interactor.enabled = false;
        _movement.enabled = false;

        _inventory.Set_Inventory_Open(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public bool Is_Effect_Item(Item_SO item)
    {
        return item != null && _itemEffects.ContainsKey(item);
    }
}