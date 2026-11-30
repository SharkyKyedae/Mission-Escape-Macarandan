
using UnityEngine;

public class Terminal : MonoBehaviour
{
    private bool playerNearby;
    private bool activated;

    public Renderer terminalRenderer;
    public Color activatedColor = Color.green;

    void Update()
    {
        if (playerNearby && !activated && Input.GetKeyDown(KeyCode.E))
        {
            activated = true;

            GameManager.instance.ActivateTerminal();

            terminalRenderer.material.color = activatedColor;

            Debug.Log("Terminal Activated!");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            Debug.Log("Press E to activate terminal");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}
