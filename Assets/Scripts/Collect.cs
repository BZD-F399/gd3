
using UnityEngine;

public class Collect : MonoBehaviour
{
    [SerializeField] private FuelManager fuelManager;

    private bool hasBeenCollected = false;

    private void OnTriggerEnter(Collider other)
    {
        // Only allow the player to collect the fuel can.
        if (!other.CompareTag("Player"))
        {
            return;
        }

        // Prevent the same can from being collected twice.
        if (hasBeenCollected)
        {
            return;
        }

        hasBeenCollected = true;

        // Tell the manager that a fuel can was collected.
        if (fuelManager != null)
        {
            fuelManager.CollectFuelCan();
        }
        else
        {
            Debug.LogWarning("FuelManager has not been assigned!", this);
        }

        // Remove the fuel can from the scene.
        Destroy(gameObject);
    }
}
