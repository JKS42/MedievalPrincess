using UnityEngine;

public enum ItemType
{
    Weapon,
    Shield,
    Armor,
    Consumable,
    Misc
}

[CreateAssetMenu(menuName = "Items/Item Definition", fileName = "NewItem")]
public class ItemDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    public ItemType type;
    public Sprite icon;
    public GameObject worldPrefab;
    public GameObject equipPrefab;
    public int maxStack = 1;
}
