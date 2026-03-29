using TMPro;
using UnityEngine;

// Este script se encarga de hacer el parpadeo del texto que avisa al jugador que debe pulsar para empezar el combate
public class BlinkText : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;                      // Texto que parpadea
    private void Update()
    {
        if (Time.timeScale == 0)                                // Si todavía no se ha empezado el combate o está en el tutorial
        {
            float alpha = Mathf.PingPong(Time.unscaledTime, 1f);// Modifica la transparencia
            Color c = text.color;                               // Se coge el color del texto para poder cambiarle la transparencia
            c.a = alpha;                                        // Se cambia
            text.color = c;                                     // Y se hace efectivo el cambio
        }else if (Time.timeScale == 1 && ((Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.Mouse0))))   // Si no está en el tutorial y se pulsa Espacio o click Izquierdo
        {
            Destroy(gameObject);                                // Se destruye porque no se va a usar más y se volverá a cargar cuando haya un nuevo nivel
        }
    }
}