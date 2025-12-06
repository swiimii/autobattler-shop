using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "StoreItem", menuName = "Scriptable Objects/StoreItem")]
public class ShopItem : ScriptableObject
{
    public Sprite shopImage;
    public string itemName;
    public int unitsAvailable;
    public GameObject itemPrefab;
}
