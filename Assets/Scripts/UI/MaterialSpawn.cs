using UnityEngine;

// Este script se encarga de hacer el efecto de desvanecimiento cuando el slime da un material
public class MaterialSpawn : MonoBehaviour
{
    [SerializeField] SpriteRenderer materialRenderer;       // Sprite del material
    
    float pastTime = 0;                                     // Variable con la que se reiniciara el tiempo al empezar un nuevo desvanecimiento
    
    Vector3 displacement = new Vector3(0, 0.5f, 0);         // Velocidad de desplazamiento que tiene la imagen hacia arriba
    Color initialColor;                                     // Transparencia inicial

    void Start()
    {
        initialColor = materialRenderer.color;              // Se recoge el color del material
    }

    void Update()
    {
        // Movimiento
        transform.position += displacement * Time.deltaTime;// Se desplaza hacia arriba

        // Desvanecido
        pastTime += Time.deltaTime;                         // Se le suma el tiempo para ir cambiando la transparencia
        float alpha = Mathf.Lerp(1, 0, pastTime / 1);       // Cogemos el valor para tener el grado de transparencia
        materialRenderer.color = new Color(initialColor.r, initialColor.g, initialColor.b, alpha);  // Se cambia la transparencia

        if (pastTime >= 1)
        {
            Destroy(gameObject);                            // Cuando se haya completado el ciclo se destruye
        }
    }
}