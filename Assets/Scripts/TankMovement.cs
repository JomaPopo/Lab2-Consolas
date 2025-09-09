using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class TankMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 150f;
    private float originalMoveSpeed;  // Guardamos la velocidad original

    private Vector2 moveInput;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        originalMoveSpeed = moveSpeed;  // Guardamos el valor original de la velocidad
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        Vector3 movement = rb.rotation * Vector3.forward * moveInput.y * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);

        float rotation = moveInput.x * rotationSpeed * Time.fixedDeltaTime;
        Quaternion turn = Quaternion.Euler(0f, rotation, 0f);
        rb.MoveRotation(rb.rotation * turn);
    }

    // Método para activar el buff de velocidad
    public void ActivateSpeedBuff(float speedBoostAmount, float buffDuration)
    {
        moveSpeed *= speedBoostAmount;  // Aumentamos la velocidad del tanque
        StartCoroutine(DeactivateSpeedBuff(buffDuration));  // Después de buffDuration, restauramos la velocidad
    }

    // Método para desactivar el buff de velocidad después de buffDuration
    private IEnumerator DeactivateSpeedBuff(float buffDuration)
    {
        yield return new WaitForSeconds(buffDuration);  // Esperamos la duración del buff
        moveSpeed = originalMoveSpeed;  // Restauramos la velocidad original
    }
}
