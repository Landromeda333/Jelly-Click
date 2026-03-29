using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class RecolectionLoopManager : MonoBehaviour
{
    /* Scripts */
    [SerializeField] AudioManager audioManager;                     // Controlador del audio

    /* Objetos */
    [SerializeField] GameObject[] scenesButtons = new GameObject[2];// Botones que llevan al menú o al inventario
    [SerializeField] GameObject tutorialPrefab;                     // Panel del tutorial
    [SerializeField] GameObject panel;                              // Panel con la opción de eliminar el objeto
    
    /* Image */
    [SerializeField] Image resultGameTitleImage;                    // Imagen del título de Victoria/Derrota
    [SerializeField] Image[] buttonRewardsSprites = new Image[20];  // Imágenes del loot

    /* Sprite */
    [SerializeField] Sprite[] resultGameTitleSprites;               // Sprites para el título del resultado de la partida (victoria[0], derrota[1])
    
    /* Button */
    [SerializeField] Button[] buttonRewards = new Button[20];       // Botones del loot
    
    /* TextMeshPro*/
    [SerializeField] TextMeshProUGUI jellyPointsEarned;             // Texto con los jellys points ganados
    [SerializeField] TextMeshProUGUI coinPointsEarned;              // Texto con las monedas ganadas
    [SerializeField] TextMeshProUGUI tooMuchItemsAlert;             // Texto con el aviso de inventario lleno
    
    /* Canvas */
    [SerializeField] Canvas canvas;                                 // Canvas donde instanciar el tutorial

    float timer;                                                    // Temporizador para mostrar el título de Derrota
    int buttonNumber;                                               // Número del botón pulsado
    int inventorySlotsEmpty;                                        // Cantidad de espacios vacíos en el inventario
    int itemsAmount;                                                // Cantidad de loot conseguido
    
    void Start()
    {
        // Si es la primera vez que accede al loot pone el tutorial
        if (PlayerPrefs.GetInt("firstLoot") == 0)
        {
            Instantiate(tutorialPrefab, canvas.transform.position, Quaternion.identity, canvas.transform);
        }

        // Dependiendo del resultado del combate
        if (PlayerPrefs.GetString("resultGame") == "Victory") 
        {
            audioManager.musicSounds.clip = audioManager.audioClips[1]; // Reproduce la música
            audioManager.musicSounds.Play();
            scenesButtons[1].SetActive(true);                           // Activa el botón que va al inventario
        }
        else
        {
            audioManager.musicSounds.clip = audioManager.audioClips[2];
            audioManager.musicSounds.Play();
            scenesButtons[0].SetActive(true);                           // Activa el botón que va al menú
        }

        // Recorre todos los botones para activar los que tengan loot
        for (int i = 0; i < 20;i++)
        {
            if (PlayerPrefs.GetInt("objectsEarned" + i) != 0)
            {
                buttonRewards[i].interactable = true;   // Activa el botón
                buttonRewardsSprites[i].enabled = true; // Activa la imagen
                
                // Busca la imagen del objeto dependiendo de su "ID"
                if (PlayerPrefs.GetInt("objectsEarned" + i) < 11)
                {
                    buttonRewardsSprites[i].sprite = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("objectsEarned" + i) - 1].portrait;
                }
                else if (PlayerPrefs.GetInt("objectsEarned" + i) >= 11 && PlayerPrefs.GetInt("objectsEarned" + i) < 21)
                {
                    buttonRewardsSprites[i].sprite = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("objectsEarned" + i) - 11].portrait;
                }
                else if (PlayerPrefs.GetInt("objectsEarned" + i) >= 21 && PlayerPrefs.GetInt("objectsEarned" + i) < 45)
                {
                    buttonRewardsSprites[i].sprite = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("objectsEarned" + i) - 21].portrait;
                }
                else if (PlayerPrefs.GetInt("objectsEarned" + i) >= 45 && PlayerPrefs.GetInt("objectsEarned" + i) < 51)
                {
                    buttonRewardsSprites[i].sprite = ScriptableObjectsContainer.publicMaterialsData[PlayerPrefs.GetInt("objectsEarned" + i) - 45].materialSprite;
                }
                itemsAmount++;  // Cuenta ese objeto
            }

            // Cuenta a su vez los espacios vacíos en el inventario
            if (PlayerPrefs.GetInt("inventoryObject" + i) == 0)
            {
                inventorySlotsEmpty++;
            }
        }

        // Si hay más loot que espacio en el inventario
        if (inventorySlotsEmpty-itemsAmount < 0)
        {
            tooMuchItemsAlert.enabled = true;   // Activa el aviso
            tooMuchItemsAlert.text = "Elimina "+-(inventorySlotsEmpty-itemsAmount) + " objetos";        // Actualiza el texto con la cantidad correspondiente
        }

        jellyPointsEarned.text = "+ " + PlayerPrefs.GetInt("jellysPointsAmountEarned").ToString("0");   // Actualiza los puntos jelly conseguidos
        coinPointsEarned.text = "+ " + PlayerPrefs.GetInt("coinsAmountEarned").ToString("0");           // Actualiza las monedas conseguidas
    }

    private void LateUpdate()
    {
        // Como solo tiene que cambiar cuando es derrota
        if (PlayerPrefs.GetString("resultGame") == "Defeat")
        {
            // Sincroniza el cambio del título con la música
            if (timer < 3)
            {
                timer += Time.deltaTime;
            }
            else if (resultGameTitleImage.fillAmount > 0 && timer >= 3)
            {
                resultGameTitleImage.fillAmount -= Time.deltaTime;
            }
        }
    }

    /* Métodos */

    // Muestra el panel con la opción de eliminar el objeto al pulsar su botón
    public void ShowPanel(int numbeButton)
    {
        panel.transform.position = new Vector2(buttonRewards[numbeButton].gameObject.transform.position.x, buttonRewards[numbeButton].gameObject.transform.position.y + 50); // Coloca el panel en su sitio
        buttonNumber = numbeButton;         // Actualiza el botón que ha sido pulsado
        panel.SetActive(!panel.activeSelf); // Según el estado en el que estaba, lo activa o desactiva
    }

    // Borra el objeto seleccionado
    public void DeleteItem()
    {
        buttonRewards[buttonNumber].interactable = false;       // Al vaciar ese espacio vuelve al botón inutilizable
        buttonRewardsSprites[buttonNumber].enabled = false;     // Desactiva la imagen para imitar el estar vacío
        PlayerPrefs.SetInt("objectsEarned" + buttonNumber, 0);  // Vacía el PlayerPref
        itemsAmount--;                                          // Lo descuenta
        if (tooMuchItemsAlert.enabled == true)                  // Si hay una alerta
        {
            if (inventorySlotsEmpty - itemsAmount < 0)          // Si aún sobran objetos
            {
                tooMuchItemsAlert.text = "Elimina " + -(inventorySlotsEmpty - itemsAmount) + " objetos";
            }
            else
            {
                tooMuchItemsAlert.enabled = false;
            }
        }
        panel.SetActive(false);                                 // Oculta el panel con la opción de eliminar
    }

    // Pasa al siguiente nivel
    public void NextLevel()
    {
        if (inventorySlotsEmpty - itemsAmount >= 0 && itemsAmount != 0)     // Si hay loot y suficiente espacio en el inventario
        {
            for (int i = 0; i < 20; i++)                                    // Recorre el loot
            {
                if (PlayerPrefs.GetInt("objectsEarned" + i) != 0)           // Si no está vacío
                {
                    for (int j = 0; j < 20; j++)                            // Recorre el inventario
                    {
                        if (PlayerPrefs.GetInt("inventoryObject" + j) == 0) // Si hay un espacio vacío
                        {
                            PlayerPrefs.SetInt("inventoryObject" + j, PlayerPrefs.GetInt("objectsEarned" + i)); // Guarda el objeto en el inventario
                            break;
                        }
                    }
                }
            }
            PlayerPrefs.Save();
        }
        SceneManager.LoadScene("Inventory");
    }

    // Va al menú
    public void GoMainMenu()
    {
        for (int i = 1; i < 11; i++)
        {
            // Mira si hay un nuevo record
            if (PlayerPrefs.GetInt("currentLevel") > PlayerPrefs.GetInt("highScore" + i))
            {
                // Si lo hay, mueve el resto de records hacia abajo
                for (int j = i; j < 11; j++)
                {
                    PlayerPrefs.SetInt("highScore" + j + 1, PlayerPrefs.GetInt("highScore" + j));
                }
                PlayerPrefs.SetInt("highScore" + i, PlayerPrefs.GetInt("currentLevel"));
                break;
            }
        }
        // Guarda los materiales conseguidos en sus respectivas cuentas
        for (int i = 0; i < 20; i++)
        {
            if (PlayerPrefs.GetInt("inventoryObject" + i) >= 45)
            {
                PlayerPrefs.SetInt(ScriptableObjectsContainer.nombresPlayerPrefsItem[PlayerPrefs.GetInt("inventoryObject" + i) - 45], PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsItem[PlayerPrefs.GetInt("inventoryObject" + i) - 45]) + 1);
                PlayerPrefs.SetInt("inventoryObject" + i, 0);
            }
        }

        // Guarda el dinero
        PlayerPrefs.SetInt("jellysPointsAmount", PlayerPrefs.GetInt("jellysPointsAmount") + PlayerPrefs.GetInt("jellysPointsAmountEarned"));
        PlayerPrefs.SetInt("coinsAmount", PlayerPrefs.GetInt("coinsAmount") + PlayerPrefs.GetInt("coinsAmountEarned"));
        
        // Reinicia los contadores del dinero acumulado
        PlayerPrefs.SetInt("coinsAmountEarned", 0);
        PlayerPrefs.SetInt("jellysPointsAmountEarned", 0);
        
        PlayerPrefs.Save();
        SceneManager.LoadScene("MainMenu");
    }
}