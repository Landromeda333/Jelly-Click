using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//# Este script maneja la información que hay en los paneles de la ventana de construcción de materiales #//
public class CraftPanelsUpdate : MonoBehaviour
{
    /* Scripts */
    [SerializeField] CraftPanelManager craftPanelManager;                           // Acceso al script de la ventana del taller
    [SerializeField] UIController uIController;                                     // Acceso al script que maneja la interfaz del menú principal

    /* Textos */
    [SerializeField] TextMeshProUGUI[] skillName = new TextMeshProUGUI[3];          // Nombre de la característica de combate que afecta el objeto
    [SerializeField] TextMeshProUGUI[] skillValue = new TextMeshProUGUI[3];         // Valor de la cantidad de efecto que tiene el objeto sobre las características de combate
    [SerializeField] TextMeshProUGUI[] materialAmountValue = new TextMeshProUGUI[3];// Valor de la cantidad de materiales que se necesita para construir el objeto
    [SerializeField] TextMeshProUGUI itemName;                                      // Nombre del objeto
    [SerializeField] TextMeshProUGUI itemPrice;                                     // Precio del objeto

    /* Objetos */
    [SerializeField] GameObject tooltipPanel;                                       // Panel de la información de características del objeto a construir

    /* Imágenes */
    [SerializeField] Image[] materialImage = new Image[3];                          // Imagen del material que se necesita
    [SerializeField] Image itemImage;                                               // Imagen del objeto a construir

    /* Listas */
    List<int> sufficientMaterials = new List<int>();                                // Lista con los materiales necesarios para construir el objeto

    /* Botón */
    [SerializeField] Button panel;                                                  // Es el panel que contiene la información del objeto correspondiente. Es el que lleva este script

    int[] materialsAmount;                                                          // Cantidad de materiales que se tiene
    int[] materialAmountNeeded = new int[6];                                        // Cantidad de material que necesita
    int indexExt;                                                                   // Indice para la posición de cada objeto en la ventana
    int price;                                                                      // Precio para restar cuando se vaya a construir
    string section;                                                                 // Sección en la que se encuentra ahora el jugador
    int inventorySlot;                                                              // "ID" con el que el inventario podrá identificar el objeto fabricado

    /* Métodos */
    public void UpdateItemPanel(int index, string category)                         // Para saber qué objeto va en este panel se necesita el índice y la sección en la que se encuentra
    {
        // Se guarda esta información para usarla en la compra
        indexExt = index;
        section = category;

        Sprite[] materialSprite = new Sprite[6];        // Imagenes del material
        int[] combatSkills = new int[5];                // Habilidades de combate (vida[0], velocidad[1], ataque[2], defensa[3], habilidad[4])
        materialsAmount = new int[6] { PlayerPrefs.GetInt("mintLeavesAmount"), PlayerPrefs.GetInt("liquoriceAmount"), PlayerPrefs.GetInt("sweetCoalAmount"), PlayerPrefs.GetInt("steelAmount"), PlayerPrefs.GetInt("woodAmount"), PlayerPrefs.GetInt("leavesAmount") }; // Para tener siempre la información actualizada
        sufficientMaterials.Clear();                    // Se reinicia para cuando cambie de objeto
        
        switch (category)
        {
            case "helmet":
                // Se guardan los valores del casco
                combatSkills[0] = ScriptableObjectsContainer.publicHelmetsData[index].life;
                combatSkills[1] = ScriptableObjectsContainer.publicHelmetsData[index].speed;
                combatSkills[2] = ScriptableObjectsContainer.publicHelmetsData[index].attack;
                combatSkills[3] = ScriptableObjectsContainer.publicHelmetsData[index].defense;
                combatSkills[4] = ScriptableObjectsContainer.publicHelmetsData[index].skill;

                // Se guardan los materiales necesarios para fabricar ese objeto
                materialAmountNeeded[0] = ScriptableObjectsContainer.publicHelmetsData[index].mintLeaves;
                materialSprite[0] = ScriptableObjectsContainer.publicHelmetsData[index].mintSprite;

                materialAmountNeeded[1] = ScriptableObjectsContainer.publicHelmetsData[index].liquorice;
                materialSprite[1] = ScriptableObjectsContainer.publicHelmetsData[index].liquoriceSprite;

                materialAmountNeeded[2] = ScriptableObjectsContainer.publicHelmetsData[index].sweetCoal;
                materialSprite[2] = ScriptableObjectsContainer.publicHelmetsData[index].sweetCoalSprite;

                materialAmountNeeded[3] = ScriptableObjectsContainer.publicHelmetsData[index].steel;
                materialSprite[3] = ScriptableObjectsContainer.publicHelmetsData[index].steelSprite;

                materialAmountNeeded[4] = ScriptableObjectsContainer.publicHelmetsData[index].wood;
                materialSprite[4] = ScriptableObjectsContainer.publicHelmetsData[index].woodSprite;

                materialAmountNeeded[5] = ScriptableObjectsContainer.publicHelmetsData[index].leaves;
                materialSprite[5] = ScriptableObjectsContainer.publicHelmetsData[index].leavesSprite;

                // Se actualiza la imagen, el nombre y se guarda el precio para usarlo en la compra
                itemImage.sprite = ScriptableObjectsContainer.publicHelmetsData[index].portrait;
                itemName.text = ScriptableObjectsContainer.publicHelmetsData[index].itemName;
                price = ScriptableObjectsContainer.publicHelmetsData[index].priceToBuy;
                
                inventorySlot = index+1;// Se guarda el "ID" de ese objeto
                break;
            case "armor":
                // Se guardan los valores de la armadura
                combatSkills[0] = ScriptableObjectsContainer.publicArmorsData[index].life;
                combatSkills[1] = ScriptableObjectsContainer.publicArmorsData[index].speed;
                combatSkills[2] = ScriptableObjectsContainer.publicArmorsData[index].attack;
                combatSkills[3] = ScriptableObjectsContainer.publicArmorsData[index].defense;
                combatSkills[4] = ScriptableObjectsContainer.publicArmorsData[index].skill;

                // Se guardan los materiales necesarios para fabricar ese objeto
                materialAmountNeeded[0] = ScriptableObjectsContainer.publicArmorsData[index].mintLeaves;
                materialSprite[0] = ScriptableObjectsContainer.publicArmorsData[index].mintSprite;

                materialAmountNeeded[1] = ScriptableObjectsContainer.publicArmorsData[index].liquorice;
                materialSprite[1] = ScriptableObjectsContainer.publicArmorsData[index].liquoriceSprite;

                materialAmountNeeded[2] = ScriptableObjectsContainer.publicArmorsData[index].sweetCoal;
                materialSprite[2] = ScriptableObjectsContainer.publicArmorsData[index].sweetCoalSprite;

                materialAmountNeeded[3] = ScriptableObjectsContainer.publicArmorsData[index].steel;
                materialSprite[3] = ScriptableObjectsContainer.publicArmorsData[index].steelSprite;

                materialAmountNeeded[4] = ScriptableObjectsContainer.publicArmorsData[index].wood;
                materialSprite[4] = ScriptableObjectsContainer.publicArmorsData[index].woodSprite;

                materialAmountNeeded[5] = ScriptableObjectsContainer.publicArmorsData[index].leaves;
                materialSprite[5] = ScriptableObjectsContainer.publicArmorsData[index].leavesSprite;

                // Se actualiza la imagen, el nombre y se guarda el precio para usarlo en la compra
                itemImage.sprite = ScriptableObjectsContainer.publicArmorsData[index].portrait;
                itemName.text = ScriptableObjectsContainer.publicArmorsData[index].itemName;
                price = ScriptableObjectsContainer.publicArmorsData[index].priceToBuy;
                
                inventorySlot = index+11;// Se guarda el "ID" de ese objeto
                break;
            case "weapon":
                // Se guardan los valores del arma
                combatSkills[0] = ScriptableObjectsContainer.publicWeaponsData[index].life;
                combatSkills[1] = ScriptableObjectsContainer.publicWeaponsData[index].speed;
                combatSkills[2] = ScriptableObjectsContainer.publicWeaponsData[index].attack;
                combatSkills[3] = ScriptableObjectsContainer.publicWeaponsData[index].defense;
                combatSkills[4] = ScriptableObjectsContainer.publicWeaponsData[index].skill;

                // Se guardan los materiales necesarios para fabricar ese objeto
                materialAmountNeeded[0] = ScriptableObjectsContainer.publicWeaponsData[index].mintLeaves;
                materialSprite[0] = ScriptableObjectsContainer.publicWeaponsData[index].mintSprite;

                materialAmountNeeded[1] = ScriptableObjectsContainer.publicWeaponsData[index].liquorice;
                materialSprite[1] = ScriptableObjectsContainer.publicWeaponsData[index].liquoriceSprite;

                materialAmountNeeded[2] = ScriptableObjectsContainer.publicWeaponsData[index].sweetCoal;
                materialSprite[2] = ScriptableObjectsContainer.publicWeaponsData[index].sweetCoalSprite;

                materialAmountNeeded[3] = ScriptableObjectsContainer.publicWeaponsData[index].steel;
                materialSprite[3] = ScriptableObjectsContainer.publicWeaponsData[index].steelSprite;

                materialAmountNeeded[4] = ScriptableObjectsContainer.publicWeaponsData[index].wood;
                materialSprite[4] = ScriptableObjectsContainer.publicWeaponsData[index].woodSprite;

                materialAmountNeeded[5] = ScriptableObjectsContainer.publicWeaponsData[index].leaves;
                materialSprite[5] = ScriptableObjectsContainer.publicWeaponsData[index].leavesSprite;

                // Se actualiza la imagen, el nombre y se guarda el precio para usarlo en la compra
                itemImage.sprite = ScriptableObjectsContainer.publicWeaponsData[index].portrait;
                itemName.text = ScriptableObjectsContainer.publicWeaponsData[index].itemName;
                price = ScriptableObjectsContainer.publicWeaponsData[index].priceToBuy;
                
                inventorySlot = index + 21;// Se guarda el "ID" de ese objeto
                break;
        }
        // Se actualiza el precio
        itemPrice.text = price.ToString("0");

        // Este for actualiza los valores que aportan los objetos
        int textIndex = 0;                                                  // Índice que se usará para excluir los valores nulos y que así aparezacan seguidos los valores que aporten
        for (int i = 0; i < combatSkills.Length; i++)
        {
            if (combatSkills[i] != 0)                                       // Si su valor no es nulo
            {
                if (combatSkills[i] < 0)                                    // Si perjudica
                {
                    skillValue[textIndex].color = Color.red;                // Se muestra en rojo
                    skillValue[textIndex].text = combatSkills[i].ToString();
                }
                else                                                        // Si ayuda
                {
                    skillValue[textIndex].color = Color.darkGreen;          // Se muestra en verde
                    skillValue[textIndex].text = "+" + combatSkills[i].ToString();

                }
                skillName[textIndex].text = ScriptableObjectsContainer.combatSkillName[i]; // Se muestra el nombre de la característica
                textIndex++;                                                // Se aumenta el indice
            }
        }

        // Este for actualiza la información de los materiales necesarios para fabricar el objeto
        int materialIndex = 0;                                              // Misma función que el textIndex
        for (int j = 0; j < 6; j++)
        {
            if (materialAmountNeeded[j] != 0)                               // Si necesita de ese material
            {
                if (materialsAmount[j] < materialAmountNeeded[j])           // Si tiene menos que de los que necesita
                {
                    materialAmountValue[materialIndex].color = Color.red;   // Se muetra en rojo
                    panel.interactable = false;                             // Y se bloquea el panel
                }
                else                                                        // Si tiene los necesarios
                {
                    materialAmountValue[materialIndex].color = Color.darkGreen; // Se muestra en verde
                    sufficientMaterials.Add(j);                                 // Se añade a la lista de metriales suficientes
                }
                materialImage[materialIndex].sprite = materialSprite[j];
                materialAmountValue[materialIndex].text = materialAmountNeeded[j].ToString();
                materialIndex++;
            }
            uIController.materialAmountText[j].text = materialsAmount[j].ToString("0");
        }

        // Si no tiene los materiales o el dinero necesarios se bloquea el botón
        if (sufficientMaterials.Count != 3 || PlayerPrefs.GetInt("jellysPointsAmount") < price)
        {
            panel.interactable = false;
        }
        else
        {
            panel.interactable = true;
        }
    }

    // Compra del objeto
    public void BuyAnItem()
    {
        if (PlayerPrefs.GetInt("inventoryAmount")<20)           // Si tiene espacio en el inventario
        {
            // Recorre todos los materiales que necesita para construirlo y hace la correspondiente resta y actualización de la cantidad de ese material
            for (int i = 0; i < sufficientMaterials.Count; i++)
            {
                PlayerPrefs.SetInt(ScriptableObjectsContainer.nombresPlayerPrefsItem[sufficientMaterials[i]], materialsAmount[sufficientMaterials[i]] - materialAmountNeeded[sufficientMaterials[i]]);
                uIController.materialAmountText[sufficientMaterials[i]].text = PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsItem[sufficientMaterials[i]]).ToString("0");
            }

            // Recorre los slots del inventario hasta encontrar uno vacío y añadir el objeto
            for (int j = 0; j < 20; j++)
            {
                if (PlayerPrefs.GetInt("inventoryObject"+j) == 0)
                {
                    PlayerPrefs.SetInt("inventoryObject" + j, inventorySlot);
                    break;
                }
            }

            PlayerPrefs.SetInt("inventoryAmount", PlayerPrefs.GetInt("inventoryAmount") +1);            // Guarda en el inventario
            PlayerPrefs.SetInt("jellysPointsAmount", PlayerPrefs.GetInt("jellysPointsAmount") - price); // Quita el valor del objeto a las monedas que posee
            PlayerPrefs.Save();
            uIController.UpdateMoney();                                                                 // Actualiza el dinero
            UpdateItemPanel(indexExt, section);                                                         // Actualiza la información por si ya no tiene el dinero o materiales necesarios
        }
    }

    // Muestra las características del objeto al poner el ratón encima del objeto
    public void ShowTooltip()
    {
        tooltipPanel.SetActive(true);
    }

    // Oculta las características al sacar el ratón de encima del objeto
    public void HideTooltip()
    {
        tooltipPanel.SetActive(false);
    }
}