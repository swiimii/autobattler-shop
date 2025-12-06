using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Shop : MonoBehaviour
{
    /// <summary>
    /// Items available in the shop.
    /// </summary>
    public List<ShopItem> commonItems = new List<ShopItem>(), 
                          uncommonItems = new List<ShopItem>(),
                          rareItems = new List<ShopItem>(),
                          mythicItems = new List<ShopItem>(),
                          legendaryItems = new List<ShopItem>();

    /// <summary>
    /// Relative odds of getting a rarity of item.
    /// Item rolled will be determined by Random.Range(0, totalOdds) + 1
    /// </summary>
    public int commonOdds = 45;
    public int uncommonOdds = 30;
    public int rareOdds = 20;
    public int mythicOdds = 8;
    public int legendaryOdds = 3;

    public List<ShopSpace> shopSpaces = new List<ShopSpace>(5);


    private void Start()
    {
        RefreshShop();
    }

    private void Update()
    {
        // Default: press E to refresh shop
        if( Input.GetKeyDown(KeyCode.E) )
        {
            RefreshShop();
        }
    }

    public void RefreshShop()
    {
        int commonThreshold = commonOdds;
        int uncommonThreshold = commonThreshold + uncommonOdds;
        int rareThreshold = uncommonThreshold + rareOdds;
        int mythicThreshold = rareThreshold + mythicOdds;
        int legendaryThreshold = mythicThreshold + legendaryOdds;
        int maxRoll = commonOdds + uncommonOdds + rareOdds + mythicOdds + legendaryOdds;

        for( int spaceIndex = 0; spaceIndex < shopSpaces.Count; spaceIndex++ )
        {
            // 2. generate inventory data
            int roll = Random.Range(0, maxRoll) + 1;
            // Debug.Log(roll);

            ShopSpace space = shopSpaces[spaceIndex];

            if( roll <= commonThreshold ) // it's common
            {
                PopulateShopPosition(ref space, ref commonItems);
                Debug.Log("Common");
            }
            else if( roll <= uncommonThreshold ) // it's uncommon
            {
                PopulateShopPosition(ref space, ref uncommonItems);
                Debug.Log("Uncommon");
            }
            else if( roll <= rareThreshold ) // it's rare
            {
                PopulateShopPosition(ref space, ref rareItems);
                Debug.Log("Rare");
            }
            else if( roll <= mythicThreshold ) // it's mythic
            {
                PopulateShopPosition(ref space, ref mythicItems);
                Debug.Log("Mythic");
            }
            else // it's legendary
            {
                PopulateShopPosition(ref space, ref legendaryItems);
                Debug.Log("Legendary");
            }

            // modify what happens when shop button is clicked
            var button = shopSpaces[spaceIndex].GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(shopSpaces[spaceIndex].OnBuyMethod);
            button.onClick.AddListener(shopSpaces[spaceIndex].ClearSpace);

            Debug.Log(shopSpaces[spaceIndex].item.shopImage.name);
        }
    }

    public void PopulateShopPosition( ref ShopSpace space, ref List<ShopItem> possibleItems )
    {
        int itemIndex = Random.Range(0, possibleItems.Count);
        space.hasItem = true;
        space.item = possibleItems[itemIndex];
        space.img.sprite = possibleItems[itemIndex].shopImage;
    }
}
