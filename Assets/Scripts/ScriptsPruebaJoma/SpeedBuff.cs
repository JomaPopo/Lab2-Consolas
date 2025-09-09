using UnityEngine;
using System.Collections;

public class SpeedBuff : MonoBehaviour
{
    public float speedBoostAmount = 2f;  // Aumento de velocidad
    public float buffDuration = 8f;  // Duración del buff (8 segundos)

    private void OnTriggerEnter(Collider other)
    {
        // Intentamos obtener el script TankMovement desde el objeto padre del buff
        TankMovement playerMovement = other.GetComponentInParent<TankMovement>();

        // Verificamos si hemos encontrado el componente TankMovement en el objeto padre
        if (playerMovement != null)
        {
            // Desactivamos el buff inmediatamente para que no lo puedan recoger otros jugadores
            gameObject.SetActive(false);  // Lo desactivamos para evitar que otros jugadores lo recojan

            // Activamos el buff directamente desde el TankMovement
            playerMovement.ActivateSpeedBuff(speedBoostAmount, buffDuration);  // Llamamos al método en TankMovement
        }
    }
}
