
using UnityEngine;

public class HazardDamage : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.TakeDamage(1);

            if (PainFlash.instance != null)
            {
                PainFlash.instance.Flash();
            }

            Debug.Log("Player hit a hazard!");
        }
    }
}
