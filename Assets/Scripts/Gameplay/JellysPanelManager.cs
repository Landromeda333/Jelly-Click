using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JellysPanelManager : MonoBehaviour
{
    /* Scripts */
    [SerializeField] UIController uIController;                                 // Acceso al script del controlador de la UI
    [SerializeField] AudioManager audioManager;                                 // Acceso al script del control del audio
    
    /* Objetos */
    [SerializeField] GameObject tutorialPrefab;                                 // Panel del tutorial
    [SerializeField] GameObject jellysPanel;                                    // Panel de la tienda de jellys
    [SerializeField] GameObject[] buttonArrow = new GameObject[2];              // Flechas para cambiar de slimes
    
    /* Imágenes */
    [SerializeField] Image jellyButtonImage;                                    // Imagen del botón que abre la ventana de la tienda de jellys
    [SerializeField] Image displayJellys;                                       // Imagen que mustra a la jelly en la ventana de compras de jellys
    [SerializeField] Image padlock;                                             // Imagen de candado que se muestra en las jellys bloqueadas
    [SerializeField] Image moneyIcon;                                           // Icono de la moneda en el precio
    [SerializeField] Image[] imageSellJelly = new Image[3];                     // Imágenes de los botones para vender jellys
    
    /* Sprites */
    [SerializeField] Sprite[] moneySprites = new Sprite[2];                     // Sprites de las monedas (jellysPoints[0], coins[1])

    /* Textos */
    [SerializeField] TextMeshProUGUI jellyPriceText;                            // Precio de la jelly en el panel de compra de jelys
    [SerializeField] TextMeshProUGUI jellyNumerationText;                       // Numeración de las jellys en el panel de compra de jelys
    [SerializeField] TextMeshProUGUI jellyNameText;                             // Nombre de la jelly en el panel de compra de jelys
    [SerializeField] TextMeshProUGUI[] jellyInfotText = new TextMeshProUGUI[5]; // Texto de las características de la jelly

    /* Boton */
    [SerializeField] Button[] sellJellyButton = new Button[3];                  // Botones para vender las jellys
    
    /* Canvas */
    [SerializeField] Canvas canvas;                                             // Canvas donde instanciar el tutorial
    
    int index = 0;                                                              // Marca el orden en el que se muestran las jellys en la ventana de compra de jellys

    private void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            // Si hay una jelly
            if (PlayerPrefs.GetInt("jellyCombat" + i) != 0)
            {
                // La instancia en el menú
                Instantiate(ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + i) - 1].jellyPrefab, new Vector2(Random.Range(-12, -1.6f), Random.Range(2, 5)), Quaternion.identity);
                imageSellJelly[i].sprite = ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + i) - 1].portrait;
                imageSellJelly[i].enabled = true;       // Muestra su imagen en el botón de venta
                sellJellyButton[i].interactable = true; // Activa el botón de venta
            }
        }
    }

    // Abre la ventana de la tienda de jellys
    public void JellysWindow()
    {
        // Si es la primera vez que la abre le aparecerá el tutorial
        if (PlayerPrefs.GetInt("jellyShopOpened") == 0)
        {
            Instantiate(tutorialPrefab, new Vector2(-7.63f,3.9f), Quaternion.identity, canvas.transform);
        }
        jellysPanel.SetActive(true);// Muestra la ventana
        index = 0;                  // Inicia el index
        UpdateJellysWindow();       // Actualiza la información de la ventana
    }

    // Actualiza la información de la ventana
    public void UpdateJellysWindow()
    {
        // Si la jelly está desbloqueada
        if (PlayerPrefs.GetInt("jelly" + index) == 1)
        {
            displayJellys.color = Color.white;  // Se muestra la imagen
            padlock.enabled = false;            // Se oculta el candado
            
            // En el caso de que se quede sin dinero y sin jellys
            if (PlayerPrefs.GetInt("jellysPointsAmount") < ScriptableObjectsContainer.publicCharacterData[index].priceToBuy && PlayerPrefs.GetInt("jellysAmount") == 0)
            {
                jellyPriceText.text = "0"; // La primera jelly es gratuita
            }
            // Si no, muestra el precio original
            else
            {
                jellyPriceText.text = ScriptableObjectsContainer.publicCharacterData[index].priceToBuy.ToString("0");
            }
            moneyIcon.sprite = moneySprites[0]; // Pone la imagen de la moneda que se debe usar
        }
        // Si está bloqueada
        else
        {
            displayJellys.color = Color.black;  // Se oculta la imagen
            padlock.enabled = true;             // Se muestra el candado
            jellyPriceText.text = ScriptableObjectsContainer.publicCharacterData[index].priceForUnlock.ToString("0"); // Se actualiza el precio
            moneyIcon.sprite = moneySprites[1]; // Se cambia la imagen de la moneda que corresponde
        }

        // Se ponen los valores en la tabla de información sobre la jelly
        jellyInfotText[0].text = ScriptableObjectsContainer.publicCharacterData[index].life.ToString();
        jellyInfotText[1].text = ScriptableObjectsContainer.publicCharacterData[index].speed.ToString();
        jellyInfotText[2].text = ScriptableObjectsContainer.publicCharacterData[index].attack.ToString();
        jellyInfotText[3].text = ScriptableObjectsContainer.publicCharacterData[index].defense.ToString();
        jellyInfotText[4].text = ScriptableObjectsContainer.publicCharacterData[index].skill.ToString();

        // Se actualizan la imagen, número de jelly y su nombre
        displayJellys.sprite = ScriptableObjectsContainer.publicCharacterData[index].portrait;
        jellyNumerationText.text = "#" + ScriptableObjectsContainer.publicCharacterData[index].jellyNumber.ToString("00");
        jellyNameText.text = ScriptableObjectsContainer.publicCharacterData[index].characterName;
    }

    // Cambia el jelly que debe aparecer en la ventana
    public void ChangeJellyToBuy(GameObject button)
    {
        // Si pulsa la flecha izquierda
        if (button.name == "PanelLeft")
        {
            // Activa la flecha derecha si estaba desactivada por estar al final
            if (!buttonArrow[1].activeSelf)
            {
                buttonArrow[1].SetActive(true);
            }
            index--;
            if (index - 1 < 0)
            {
                button.SetActive(false);
            }
        }
        // Si pulsa la flecha derecha
        else if (button.name == "PanelRight")
        {
            // Activa la flecha izquierda si estaba desactivada por estar al principio
            if (!buttonArrow[0].activeSelf)
            {
                buttonArrow[0].SetActive(true);
            }
            index++;
            if ((index + 1) >= 12)
            {
                button.SetActive(false);
            }
        }
        UpdateJellysWindow(); // Actualiza la información
    }

    // Desbloquea o compra la jelly escogida
    public void BuyAJelly()
    {
        // Si la jelly no se ha desbloqueado, la anteriror sí y se tiene las suficientes monedas
        if (PlayerPrefs.GetInt("jelly" + index) == 0 && PlayerPrefs.GetInt("coinsAmount") >= ScriptableObjectsContainer.publicCharacterData[index].priceForUnlock && (PlayerPrefs.GetInt("jelly" + (index - 1), 1) == 1))
        {
            int coinsAmount = PlayerPrefs.GetInt("coinsAmount");                                // Variable local para poder hacer los cálculos de la compr
            PlayerPrefs.SetInt("jelly" + index, 1);                                             // Desbloquea la jelly
            coinsAmount -= ScriptableObjectsContainer.publicCharacterData[index].priceForUnlock;// Resta el precio de la jelly a las monedas
            PlayerPrefs.SetInt("coinsAmount", coinsAmount);                                     // Actualiza la cantidad de monedas que posee el jugador
            audioManager.efectsSounds.clip = audioManager.audioClips[7];
            audioManager.efectsSounds.Play();
        }
        else if (PlayerPrefs.GetInt("jellysAmount") < 3 && PlayerPrefs.GetInt("jelly" + index) == 1 && PlayerPrefs.GetInt("jellysPointsAmount") >= ScriptableObjectsContainer.publicCharacterData[index].priceToBuy) // Si todavía no se ha llegado a la cantidad máxima de jellys
        {
            for (int i = 0; i < 3; i++)
            {
                if (PlayerPrefs.GetInt("jellyCombat" + i) == 0)
                {
                    PlayerPrefs.SetInt("jellysPointsAmount", PlayerPrefs.GetInt("jellysPointsAmount") - ScriptableObjectsContainer.publicCharacterData[index].priceToBuy); // Se actualiza la cantidad de jellys que posee el jugador
                    PlayerPrefs.SetInt("jellyCombat" + i, (index + 1));
                    sellJellyButton[i].interactable = true;
                    imageSellJelly[i].enabled = true;
                    imageSellJelly[i].sprite = ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + i) - 1].portrait;
                    audioManager.efectsSounds.clip = audioManager.audioClips[4];
                    audioManager.efectsSounds.Play();
                    Instantiate(ScriptableObjectsContainer.publicCharacterData[index].jellyPrefab, new Vector2(Random.Range(-12, -1.6f), Random.Range(2, 5)), Quaternion.identity); // Se instancia la jelly correspondiente
                    PlayerPrefs.SetInt("jellysAmount", PlayerPrefs.GetInt("jellysAmount") + 1);
                    break;
                }
            }
        }
        // En el caso de que no tenga ni jellys ni dinero se le da la primera jelly gratis
        else if (PlayerPrefs.GetInt("jellysAmount") == 0 && PlayerPrefs.GetInt("jellysPointsAmount") < ScriptableObjectsContainer.publicCharacterData[0].priceToBuy)
        {
            PlayerPrefs.SetInt("jellyCombat0", 1);
            sellJellyButton[0].interactable = true;
            imageSellJelly[0].enabled = true;
            imageSellJelly[0].sprite = ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat0") - 1].portrait;
            audioManager.efectsSounds.clip = audioManager.audioClips[4];
            audioManager.efectsSounds.Play();
            Instantiate(ScriptableObjectsContainer.publicCharacterData[0].jellyPrefab, new Vector2(Random.Range(-12, -1.6f), Random.Range(2, 5)), Quaternion.identity); // Se instancia la jelly correspondiente
            PlayerPrefs.SetInt("jellysAmount", PlayerPrefs.GetInt("jellysAmount") + 1);
        }
        PlayerPrefs.Save();                                                                         // Se guarda todo
        UpdateJellysWindow();                                                          // Se actualiza la ventana de la compra de jellys
        uIController.UpdateMoney();                                                                 // Se actualiza los textos del dinero
    }

    // Vende las jellys que hay en la equipación
    public void SellJely(int buttonNum)
    {
        if (GameObject.Find(ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + buttonNum)-1].characterName + "(Clone)"))
        {
            Destroy(GameObject.Find(ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + buttonNum)-1].characterName + "(Clone)")); // Destruye la jelly del menú
            PlayerPrefs.SetInt("jellysPointsAmount", PlayerPrefs.GetInt("jellysPointsAmount") +ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + buttonNum) - 1].priceToBuy/2); // Devuelve al jugador la mitad de su valor
            PlayerPrefs.SetInt("jellyCombat" + buttonNum, 0);// Se vacía su espacio
            PlayerPrefs.SetInt("jellysAmount", PlayerPrefs.GetInt("jellysAmount") - 1); // Se resta a la cantidad total de jellys
            PlayerPrefs.SetInt("jellyHelth"+buttonNum,0);                               // Se vacía el dato guardado de su salud

            // LLeva su equipamiento al inventario
            for (int i = 0; i < 20; i++)                    // Recorre el inventario
            {
                if (PlayerPrefs.GetInt("inventoryObject" + i) == 0 && PlayerPrefs.GetInt("helmetJelly" + buttonNum) != 0)
                {
                    PlayerPrefs.SetInt("inventoryObject" + i, PlayerPrefs.GetInt("helmetJelly" + buttonNum));
                    PlayerPrefs.SetInt("helmetJelly" + buttonNum, 0);
                    PlayerPrefs.SetInt("inventoryAmount", PlayerPrefs.GetInt("inventoryAmount")+1);
                }
                if (PlayerPrefs.GetInt("inventoryObject" + i) == 0 && PlayerPrefs.GetInt("armorJelly" + buttonNum) != 0)
                {
                    PlayerPrefs.SetInt("inventoryObject" + i, PlayerPrefs.GetInt("armorJelly" + buttonNum));
                    PlayerPrefs.SetInt("armorJelly" + buttonNum, 0);
                    PlayerPrefs.SetInt("inventoryAmount", PlayerPrefs.GetInt("inventoryAmount") + 1);
                }
                if (PlayerPrefs.GetInt("inventoryObject" + i) == 0 && PlayerPrefs.GetInt("weaponJelly" + buttonNum) != 0)
                {
                    PlayerPrefs.SetInt("inventoryObject" + i, PlayerPrefs.GetInt("weaponJelly" + buttonNum));
                    PlayerPrefs.SetInt("weaponJelly" + buttonNum, 0);
                    PlayerPrefs.SetInt("inventoryAmount", PlayerPrefs.GetInt("inventoryAmount") + 1);
                }
            }
            PlayerPrefs.Save();

            // Si vende la jelly y sigue sin tener suficiente para la primera jelly
            if (PlayerPrefs.GetInt("jellysPointsAmount") < ScriptableObjectsContainer.publicCharacterData[index].priceToBuy && PlayerPrefs.GetInt("jellysAmount") == 0)
            {
                jellyPriceText.text = "0";
            }
            uIController.UpdateMoney();                     // Actualiza el dinero
            imageSellJelly[buttonNum].enabled =false;       // Se quita la imagen del botón para vender
            sellJellyButton[buttonNum].interactable = false;// Se desactiva el botón
        }
    }
}