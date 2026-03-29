using TMPro;
using UnityEngine;
using UnityEngine.UI;

//# Este script se encarga del comportamiento de la tienda #//
public class ShopScript : MonoBehaviour
{
    /* Scripts */
    [SerializeField] UIController uIController;                                 // Acceso al script de la UI

    /* Scriptable Objects*/
    [SerializeField] MaterialData[] materialData = new MaterialData[6];         // Datos de los materiales que se pueden comprar
    [SerializeField] UpgradeData[] upgradeDatas = new UpgradeData[2];           // Datos de las mejoras que se pueden comprar

    /* GameObject */
    [SerializeField] GameObject[] itemsPanel = new GameObject[6];               // Los paneles en los que va a estar la información de los objetos a comprar
    [SerializeField] GameObject shopPanel;                                      // Ventana de la tienda
    [SerializeField] GameObject tutorialPrefab;                                 // Panel del tutorial
    
    /* Textos */
    [SerializeField] TextMeshProUGUI[] materialText = new TextMeshProUGUI[6];   // Textos de los nombres de los materiales
    [SerializeField] TextMeshProUGUI[] materialPrice = new TextMeshProUGUI[6];  // Textos de los precios de los materiales

    /* Imágenes */
    [SerializeField] Image[] materialImages = new Image[6];                     // Imágenes de los materiales

    /* Canvas */
    [SerializeField] Canvas canvas;                                             // Canvas donde se instancia el tutorial
    
    string actualSection;                                                       // Sección en la que está la tienda
   

    /* Métodos */

    // Abre la ventana de la tienda
    public void OpenWindow()
    {
        // Si es la primera vez que la abre pone el tutorial
        if (PlayerPrefs.GetInt("shopOpened") == 0)
        {
            Instantiate(tutorialPrefab, new Vector2(-7.14f,4), Quaternion.identity, gameObject.transform);
        }
        shopPanel.SetActive(true);                      // Activa la ventana
        uIController.itemsAmountPanel.SetActive(true);  // Activa el panel que muestra la cantidad de materiales que tiene el jugador
        uIController.upgradesLevels.SetActive(true);    // Activa el panel que muestra los niveles de las mejoras
        UpdateShopPanel("materials");                   // Actualiza la ventana con la información de los materiales
    }

    // Actualiza la información de la tienda
    public void UpdateShopPanel (string section)
    {
        // Se desactivan todos los paneles porque cuando cambie a la pestaña de mejoras que solo hay dos, evita que los otros paneles se muestren vacíos
        for (int i = 0; i < itemsPanel.Length; i++)
        {
            itemsPanel[i].SetActive(false);
        }

        // Si está en la sección de materiales
        if (section == "materials")
        {
            for (int i = 0; i < materialData.Length; i++)
            {
                if (PlayerPrefs.GetInt("coinsAmount") < materialData[i].materialPrice)  // Si no tiene suficiente dinero para comprarlo
                {
                    itemsPanel[i].GetComponent<Button>().interactable = false;          // Bloquea el botón
                }
                else
                {
                    itemsPanel[i].GetComponent<Button>().interactable = true;           // Si puede comprarlo, lo activa
                }
                itemsPanel[i].SetActive(true);                                          // Muestra el panel
                materialImages[i].sprite = materialData[i].materialSprite;              // Actualiza la imagen
                materialText[i].text = materialData[i].materialName;                    // Actualiza el nombre del material
                materialPrice[i].text = materialData[i].materialPrice.ToString("0");    // Actualiza el precio del material
            }
        }
        // Si está en la sección de mejoras
        else
        {
            for (int i = 0; i < upgradeDatas.Length; i++)
            {
                if (PlayerPrefs.GetInt("coinsAmount") < upgradeDatas[i].upgradePrice * 1.3f * PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsUpgrades[i]))
                {
                    itemsPanel[i].GetComponent<Button>().interactable = false;
                }
                else
                {
                    itemsPanel[i].GetComponent<Button>().interactable = true;
                }
                itemsPanel[i].SetActive(true);
                materialImages[i].sprite = upgradeDatas[i].upgradeSprite;
                materialText[i].text = upgradeDatas[i].upgradeName;
                materialPrice[i].text = Mathf.RoundToInt(1.3f*upgradeDatas[i].upgradePrice * PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsUpgrades[i])).ToString("0");   // Como solo se maneja numeros entero se debe pasar a entero
            }
        }

        // Actualiza la información de los materiales que posee el jugador
        for (int i = 0; i < materialData.Length; i++)
        {
            uIController.materialAmountText[i].text = PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsItem[i]).ToString("0");
        }

        // Actualiza la información del panel de las mejoras
        for (int i = 0; i < upgradeDatas.Length; i++)
        {
            uIController.upgradeAmountText[i].text = "Lvl " + PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsUpgrades[i]).ToString("0");
        }

        // Guarda la sección actual
        actualSection = section;
    }

    // Gestiona la compra de los materiales y mejoras
    public void BuyItem(int itemNumber)                     // Requiere un número para saber qué está comprando
    {
        int totalCoins = PlayerPrefs.GetInt("coinsAmount"); // Guarda el dinero total al comprar para después guardalo en el PlayerPref
        int itemAmount;                                     // Guarda la cantidad/nivel de lo que compra
        
        // Si compra un material
        if (actualSection == "materials")
        {
            if (PlayerPrefs.GetInt("coinsAmount") > materialData[itemNumber].materialPrice) // Si tiene suficiente dinero
            {
                totalCoins = PlayerPrefs.GetInt("coinsAmount") - materialData[itemNumber].materialPrice;            // Se guarda el resultado de la operación
                itemAmount = PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsItem[itemNumber]) + 1; // Se le suma 1 a la cantidad correspondiente
                PlayerPrefs.SetInt(ScriptableObjectsContainer.nombresPlayerPrefsItem[itemNumber], itemAmount);      // Se guarda la cantidad
                uIController.materialAmountText[itemNumber].text = PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsItem[itemNumber]).ToString("0"); // Se actualiza la información
            }
        }
        // Si compra una mejora
        else
        {
            if (PlayerPrefs.GetInt("coinsAmount") > Mathf.RoundToInt(1.3f*upgradeDatas[itemNumber].upgradePrice * PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsUpgrades[itemNumber]))) // Si tiene suficiente dinero
            {
                totalCoins = PlayerPrefs.GetInt("coinsAmount") - Mathf.RoundToInt(1.3f*upgradeDatas[itemNumber].upgradePrice * PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsUpgrades[itemNumber]));
                itemAmount = PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsUpgrades[itemNumber]) + 1;
                PlayerPrefs.SetInt(ScriptableObjectsContainer.nombresPlayerPrefsUpgrades[itemNumber], itemAmount);
                uIController.upgradeAmountText[itemNumber].text = PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsUpgrades[itemNumber]).ToString("0");
                materialPrice[itemNumber].text = Mathf.RoundToInt(1.3f * upgradeDatas[itemNumber].upgradePrice * PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsUpgrades[itemNumber])).ToString("0");
            }
        }
        PlayerPrefs.SetInt("coinsAmount", totalCoins);                  // Se guarda las monedas restantes
        PlayerPrefs.Save();
        uIController.coinsAmountText.text = totalCoins.ToString("0");   // Se actualiza el dinete
    }
}