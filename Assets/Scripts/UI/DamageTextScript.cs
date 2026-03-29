using TMPro;
using UnityEngine;

//# Este script se encarga de la aparicion de los números que muestran el daño a los personajes #//
public class DamageTextScript : MonoBehaviour
{
    public TextMeshProUGUI text;                                    // Texto que se desvanecerá
    float pastTime = 0;                                             // Tiempo para poder resetearlo cada vez que se inicie
    Color initialColor;                                             // Color del texto
    void Start()
    {
        initialColor = text.color;                                  // Se guarda el color del texto
    }

    void Update()
    {
        // Movimiento
        transform.position += new Vector3(0, 1, 0) * Time.deltaTime;// Se desplaza el tiempo hacia arriba

        // Desvanecido
        pastTime += Time.deltaTime;                                 // Se suma el tiempo para cambiar la transparencia
        float alpha = Mathf.Lerp(1, 0, pastTime / 2);
        text.color = new Color(initialColor.r, initialColor.g, initialColor.b, alpha); // Se aplica el cambio

        if (pastTime >= 2)                                          // Cuando se acabe el ciclo se destruye
        {
            Destroy(gameObject);
        }
    }

    /* Metodos */
    // Se introduce el valor del daño causado para que muestre el valor correcto
    public void SetText(string damage)
    {
        text.text = damage;
    }
}