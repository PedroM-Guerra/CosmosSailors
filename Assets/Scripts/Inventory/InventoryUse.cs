using UnityEngine;

public class InventoryUse : MonoBehaviour
{
    private HealthController _healthController;

    private void Awake()
    {
        _healthController = GetComponent<HealthController>();
    }
    public void OnHeal()
    {
        if (InventoryManager.Instance.HasFullInventory())
        {
            _healthController.Heal(50);
            InventoryManager.Instance.ClearInventory();
        }
    }
   
}
