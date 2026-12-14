using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance; 
    public Image[] slots;
    public Sprite itemSprite;
    private int itemCount = 0;

    void Awake()
    {
        Instance = this;
    }

    public void AddItem()
    {
        if (itemCount >=3)
        return;
        slots [itemCount].sprite = itemSprite;
        slots [itemCount].color = Color.white;
        itemCount++;
    }
    public bool HasFullInventory ()
    {
        return itemCount >= 3;
    }

    public void ClearInventory()
    {
        itemCount = 0;
        foreach (Image slot in slots)
        {
            slot.sprite = null;
            slot.color = new Color (1,1,1,0);
        }
    }
    
}
