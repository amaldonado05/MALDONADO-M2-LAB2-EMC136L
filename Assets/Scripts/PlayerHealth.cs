using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public Transform respawnPoint;
    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    public void RespawnPlayer()
    {
        controller.enabled = false;
        transform.position = respawnPoint.position;
        controller.enabled = true;
    }
}