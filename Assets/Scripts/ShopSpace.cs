using UnityEngine;

public class ShopSpace : MonoBehaviour
{
    public bool hasItem = false;
    [SerializeField] Sprite emptySprite;
    public ShopItem item;

    public UnityEngine.UI.Image img;

    public void Awake()
    {
        img = GetComponent<UnityEngine.UI.Image>();
    }

    public void OnBuyMethod()
    {
        if( hasItem )
        {
            Debug.Log("Purchased " + item.shopImage.name);
            // Add to some singleton list for the game session
            ClearSpace();
        }
    }

    public void ClearSpace()
    {
        hasItem = false;
        img.sprite = emptySprite;
    }
}
