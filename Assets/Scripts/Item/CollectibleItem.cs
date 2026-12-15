using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            InventoryManager.Instance.AddItem();       
            Destroy(gameObject); 
        }
    }
}
