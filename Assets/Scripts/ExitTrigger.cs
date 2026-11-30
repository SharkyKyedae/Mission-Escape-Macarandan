using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.instance.terminalsActivated >= 3)
            {
                GameManager.instance.WinGame();
            }
            else
            {
                Debug.Log("Activate all terminals first!");
            }
        }
    }
}