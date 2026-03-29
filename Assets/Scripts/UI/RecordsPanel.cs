using TMPro;
using UnityEngine;

// Este script se encarga de actualizar la información del tablón de records
public class RatingBoxScript : MonoBehaviour
{
    /* Textos */
    [SerializeField] TextMeshProUGUI[] levelRecordsText = new TextMeshProUGUI[10];  // Textos de los mayores niveles jugados
    private void OnEnable()
    {
        // Actualización de los textos de las mejores puntuaciones y tiempos
        for (int i = 0; i < 10; i++)
        {
            levelRecordsText[i].text = "Nivel " + PlayerPrefs.GetInt("highScore" + (i + 1)).ToString();
        }
    }
}