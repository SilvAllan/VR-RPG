using UnityEngine;

public class ControleVR : MonoBehaviour
{
    public float velocidade = 10.0f; // Altere este valor no Inspector para correr mais!
    private CharacterController controller;

    void Start() => controller = GetComponent<CharacterController>();

    void Update()
    {
        // Movimento relativo para onde a câmera aponta
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        move.y = 0; // Mantém o jogador no chão

        controller.Move(move * velocidade * Time.deltaTime);
    }
}