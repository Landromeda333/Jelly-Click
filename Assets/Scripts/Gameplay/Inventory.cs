using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//# Este script maneja el inventario en la escena "Inventory" #//
public class Inventory : MonoBehaviour
{
    /* Objetos */
    [SerializeField] GameObject optionsPanel;                               // Panel que contiene las opciones de equipar/mover y eliminar
    [SerializeField] GameObject informationObjectPanel;                     // Panel de los datos de los equipamientos y de las jellys
    [SerializeField] GameObject continueButton;                             // Botón que lleva al siguiente nivel
    [SerializeField] GameObject tutorialPrefab;                             // Panel del tutorial

    /* Text */
    [SerializeField] TextMeshProUGUI[] skillName = new TextMeshProUGUI[5];  // Nombre de la característica de combate que afecta el objeto
    [SerializeField] TextMeshProUGUI[] skillValue = new TextMeshProUGUI[5]; // Valor de la cantidad de efecto que tiene el objeto sobre las características de combate

    /* Imágenes */
    [SerializeField] Image[] helmetsImage = new Image[3];                   // Imágenes de los cascos de las jellys
    [SerializeField] Image[] armorsImage = new Image[3];                    // Imágenes de las armaduras de las jellys
    [SerializeField] Image[] weaponsImage = new Image[3];                   // Imágenes de las armas de las jellys
    [SerializeField] Image[] jellysImage = new Image[3];                    // Imágenes de las jellys del equipo
    [SerializeField] Image[] slotsImages = new Image[20];                   // Imágenes de los slots del inventario

    /* Botones */
    [SerializeField] Button[] helmetsButtons = new Button[3];               // Botones de los cascos
    [SerializeField] Button[] armorsButtons = new Button[3];                // Botones de las armaduras
    [SerializeField] Button[] weaponsButtons = new Button[3];               // Botones de las armas
    [SerializeField] Button[] slotsButtons = new Button[20];                // Botones del inventario

    [SerializeField] Canvas canvas;                                         // Canvas donde se instancia el tutorial

    string equipItemCategoryName;                                           // Nombre de la categoría del objeto
    bool enableMoveEquipment;                                               // Indica si está en el proceso de equipar/mover
    int inventorySlot = -1;                                                 // Guarda que botón se ha pulsado para saber que objeto se ha seleccionado en el inventario
    int slotJellyEquipmentNumber = 0;                                       // Guarda que botón se ha pulsado para saber que objeto se ha seleccionado en el equipamiento de la jelly

    int[] totalHealth = new int[3];                                         // Guarda el valor total de la vida teniendo en cuenta las aportaciones del equipamiento
    int[] totalAttack = new int[3];                                         // Guarda el valor total del ataque teniendo en cuenta las aportaciones del equipamiento
    int[] totalDefense = new int[3];                                        // Guarda el valor total de la defensa teniendo en cuenta las aportaciones del equipamiento
    int[] totalSpeed = new int[3];                                          // Guarda el valor total de la velocidad teniendo en cuenta las aportaciones del equipamiento
    int[] totalSkill = new int[3];                                          // Guarda el valor total de la habilidad teniendo en cuenta las aportaciones del equipamiento

    private void OnEnable()
    {
        // Si no hay resultado de victoria es porque ha accedido desde el menú, por lo que se le quita la posivilidad de avanzar de nivel
        if (PlayerPrefs.GetString("resultGame") != "Victory")
        {
            continueButton.SetActive(false);
        }
        // Actualiza la información de la equipación de las jellys y del inventario
        UpdateJellyEquipment();
        UpdateInventory();

        // Si es la primera vez que accede al inventario pone el tutorial
        if (PlayerPrefs.GetInt("inventoryOpened") == 0)
        {
            Instantiate(tutorialPrefab, canvas.transform.position, Quaternion.identity, canvas.transform);
        }
    }

    /* Métodos */

    // Este método lo ejecutan los botones del equipamiento de las jellys. Sirve para saber de qué categoría es el botón pulsado
    public void SetCategoryName(string categoryName)
    {
        equipItemCategoryName = categoryName;
    }

    // Muestra el panel de posibles acciones con el objeto al clicar sobre él
    public void ShowOptions(int slotNumber)
    {
        Button buttonReference = null;                      // Guarda el botón para posicionar de nuevo el panel con las opciones
        if (slotNumber < 0)                                 // Si el número es menor que 0 significa que ha pulsado un botón del equipamiento
        {
            // Este condicional controla la accion del panel con las opciones de equipar/mover y eliminar
            if (enableMoveEquipment == false && (optionsPanel.activeSelf == false || slotNumber != slotJellyEquipmentNumber)) // Si no está permitido el movimiento y no se ve el panel o pulsa sobre otro botón sin haber llegado a pulsar sobre una opción
            {
                slotJellyEquipmentNumber = slotNumber;      // Cambia de valor al del nuevo botón
                inventorySlot = -1;                         // Restablece el valor de la variable que guarda el botón del inventario pulsado
                switch (equipItemCategoryName)
                {
                    case "helmet":
                        buttonReference = helmetsButtons[(-slotNumber) - 1];// Se corrige el número para poder usarlo en el array
                        break;
                    case "armor":
                        buttonReference = armorsButtons[(-slotNumber) - 1];
                        break;
                    case "weapon":
                        buttonReference = weaponsButtons[(-slotNumber) - 1];
                        break;
                }
                ActivateOptionsPanel(buttonReference);      // Se cambia el panel de posición
            }
            // Esta condicional se cumple si va ha mover el objeto al mismo espacio en el que estaba
            else if (enableMoveEquipment == true && slotJellyEquipmentNumber == slotNumber) // Si está permitido el movimiento y tenemos el número que ha pulsado es porque lo que se quiere hace es mover
            {
                UpdateJellyEquipment();                     // Por lo que desbloquean los botones correspondientes para equipar/mover el objeto
            }
        }
        else if (slotNumber >= 0)                           // Si es mayor, es porque es del inventario
        {
            // Si es la primera pulsación o pulsa otro botón sin hacer ninguna acción
            if (enableMoveEquipment == false && (optionsPanel.activeSelf == false || slotNumber != inventorySlot))
            {
                inventorySlot = slotNumber;                 // Se coge el valor del inventario
                slotJellyEquipmentNumber = 0;               // Se resetea el valor guardado del botón del equipamiento para evitar errores por si lo ha pulsado antes de este
                buttonReference = slotsButtons[slotNumber]; // Se guarda el botón para mover el panel
                ActivateOptionsPanel(buttonReference);      // Se mueve el panel
            }
            // Esta condicional se cumple si va ha mover el objeto al mismo espacio en el que estaba
            else if (enableMoveEquipment == true && inventorySlot == slotNumber)
            {
                UpdateInventory();
            }
        }
    }

    // Bloquea los demás botones dependiendo del objeto que se vaya a equipar. Este método lo ejecuta el botón equipar/mover
    public void InteractableButtons()
    {
        if ((PlayerPrefs.GetInt("inventoryObject" + inventorySlot) >= 11 && PlayerPrefs.GetInt("inventoryObject" + inventorySlot) < 21) || (equipItemCategoryName == "armor" && slotJellyEquipmentNumber != 0)) // Si es una armadura (1ª condición para el inventario, 2ª para el equipamiento)
        {
            for (int i = 0; i < 3; i++)
            {
                helmetsButtons[i].interactable = false;
                weaponsButtons[i].interactable = false;
                if (PlayerPrefs.GetInt("jellyCombat" + i) == 0)
                {
                    armorsButtons[i].interactable = false;
                }
                armorsButtons[i].interactable = true;
            }
        }
        else if ((PlayerPrefs.GetInt("inventoryObject" + inventorySlot) >= 21 && PlayerPrefs.GetInt("inventoryObject" + inventorySlot) < 45) || (equipItemCategoryName == "weapon" && slotJellyEquipmentNumber != 0)) // Si es un arma
        {
            for (int i = 0; i < 3; i++)
            {
                helmetsButtons[i].interactable = false;
                armorsButtons[i].interactable = false;
                if (PlayerPrefs.GetInt("jellyCombat" + i) == 0)
                {
                    weaponsButtons[i].interactable = false;
                }
                weaponsButtons[i].interactable = true;

            }
        }
        else if ((PlayerPrefs.GetInt("inventoryObject" + inventorySlot) < 11 && PlayerPrefs.GetInt("inventoryObject" + inventorySlot) >= 0) || (equipItemCategoryName == "helmet" && slotJellyEquipmentNumber != 0)) // Si es un casco
        {
            for (int i = 0; i < 3; i++)
            {
                armorsButtons[i].interactable = false;
                weaponsButtons[i].interactable = false;
                if (PlayerPrefs.GetInt("jellyCombat" + i) == 0)         // Si no hay una jelly se bloquea para que no se pueda equipar en un slot vacío
                {
                    helmetsButtons[i].interactable = false;
                }
                helmetsButtons[i].interactable = true;
            }
        }
        else // En caso de que sea un material
        {
            for (int i = 0; i < 3; i++)
            {
                helmetsButtons[i].interactable = false;
                armorsButtons[i].interactable = false;
                weaponsButtons[i].interactable = false;
            }
        }
        for (int i = 0; i < 20; i++)
        {
            slotsButtons[i].interactable = true;
        }
        optionsPanel.SetActive(false);
        enableMoveEquipment = true;     // Se activa el proceso de equipar/mover
    }

    // Equipar/mover
    public void EquipItem(int equipJellyObjNum)
    {
        if (enableMoveEquipment == true)                        // Si se ha empezado la acción
        {
            if (inventorySlot >= 0)                             //Primero se ha pulsado el inventario
            {
                // Inventario -> Equipamiento
                if (equipJellyObjNum < 0)                       // Si la segunda pulsación es en el equipamiento
                {
                    equipJellyObjNum = -equipJellyObjNum - 1;   // Se convierte a número positivo
                    if (PlayerPrefs.GetInt(equipItemCategoryName + "Jelly" + equipJellyObjNum) != 0) // Si el slot del equipamiento no está vacío
                    {
                        int saveItem = PlayerPrefs.GetInt(equipItemCategoryName + "Jelly" + equipJellyObjNum); // Se guarda la información para no perderlo
                        PlayerPrefs.SetInt(equipItemCategoryName + "Jelly" + equipJellyObjNum, PlayerPrefs.GetInt("inventoryObject" + inventorySlot)); // Se cambia
                        PlayerPrefs.SetInt("inventoryObject" + inventorySlot, saveItem);// Y se coloca el anterior
                    }
                    else
                    {
                        PlayerPrefs.SetInt(equipItemCategoryName + "Jelly" + equipJellyObjNum, PlayerPrefs.GetInt("inventoryObject" + inventorySlot));
                        PlayerPrefs.SetInt("inventoryObject" + inventorySlot, 0);
                        PlayerPrefs.SetInt("inventoryAmount", PlayerPrefs.GetInt("inventoryAmount") - 1);
                    }

                }
                // Inventario -> Inventario
                else
                {
                    if (PlayerPrefs.GetInt("inventoryObject" + equipJellyObjNum) != 0) // Si el slot no está vacío
                    {
                        int saveItem = PlayerPrefs.GetInt("inventoryObject" + equipJellyObjNum);
                        PlayerPrefs.SetInt("inventoryObject" + equipJellyObjNum, PlayerPrefs.GetInt("inventoryObject" + inventorySlot));
                        PlayerPrefs.SetInt("inventoryObject" + inventorySlot, saveItem);
                    }
                    else                                                             // Si está vacío
                    {
                        PlayerPrefs.SetInt("inventoryObject" + equipJellyObjNum, PlayerPrefs.GetInt("inventoryObject" + inventorySlot));
                        PlayerPrefs.SetInt("inventoryObject" + inventorySlot, 0);
                    }
                }
            }
            else if (slotJellyEquipmentNumber < 0) // Si el primer botón ha sido el equipamiento
            {
                // Equipamiento -> Equipamiento
                if (equipJellyObjNum < 0)
                {
                    if (PlayerPrefs.GetInt(equipItemCategoryName + "Jelly" + equipJellyObjNum) != 0) // Si el slot no está vacío
                    {
                        int saveItem = PlayerPrefs.GetInt(equipItemCategoryName + "Jelly" + equipJellyObjNum);
                        PlayerPrefs.SetInt(equipItemCategoryName + "Jelly" + equipJellyObjNum, PlayerPrefs.GetInt(equipItemCategoryName + "Jelly" + ((-slotJellyEquipmentNumber) - 1)));
                        PlayerPrefs.SetInt(equipItemCategoryName + "Jelly" + ((-slotJellyEquipmentNumber) - 1), saveItem);
                    }
                    else                                                             // Si está vacío
                    {
                        PlayerPrefs.SetInt(equipItemCategoryName + "Jelly" + equipJellyObjNum, PlayerPrefs.GetInt(equipItemCategoryName + "Jelly" + ((-slotJellyEquipmentNumber) - 1)));
                        PlayerPrefs.SetInt(equipItemCategoryName + "Jelly" + ((-slotJellyEquipmentNumber) - 1), 0);
                    }
                }
                // Equipamiento -> Inventario
                else
                {
                    if (PlayerPrefs.GetInt("inventoryObject" + equipJellyObjNum) != 0) // Si el slot no está vacío
                    {
                        int saveItem = PlayerPrefs.GetInt("inventoryObject" + equipJellyObjNum);
                        PlayerPrefs.SetInt("inventoryObject" + equipJellyObjNum, PlayerPrefs.GetInt(equipItemCategoryName + "Jelly" + ((-slotJellyEquipmentNumber) - 1)));
                        PlayerPrefs.SetInt(equipItemCategoryName + "Jelly" + ((-slotJellyEquipmentNumber) - 1), saveItem);
                    }
                    else                                                             // Si está vacío
                    {
                        PlayerPrefs.SetInt("inventoryObject" + equipJellyObjNum, PlayerPrefs.GetInt(equipItemCategoryName + "Jelly" + ((-slotJellyEquipmentNumber) - 1)));
                        PlayerPrefs.SetInt(equipItemCategoryName + "Jelly" + ((-slotJellyEquipmentNumber) - 1), 0);
                        PlayerPrefs.SetInt("inventoryAmount", PlayerPrefs.GetInt("inventoryAmount") + 1);
                    }
                }
            }
            PlayerPrefs.Save();
            // Se reinicia todo
            UpdateJellyEquipment();
            UpdateInventory();
            enableMoveEquipment = false;
            inventorySlot = -1;
            slotJellyEquipmentNumber = 0;
        }
    }

    // Borrado del objeto
    public void DeleteItem()
    {
        optionsPanel.SetActive(false);  // Se oculta el panel
        if (inventorySlot >= 0)         // Si se ha pulsado sobre el inventario
        {
            PlayerPrefs.SetInt("inventoryObject" + inventorySlot, 0);
            PlayerPrefs.SetInt("inventoryAmount", PlayerPrefs.GetInt("inventoryAmount") - 1);
            UpdateInventory();
            inventorySlot = -1;
        }
        else if (slotJellyEquipmentNumber<0)// Si se ha pulsado el equipamiento
        {
            PlayerPrefs.SetInt(equipItemCategoryName + "Jelly" + ((-slotJellyEquipmentNumber) - 1), 0);
            UpdateJellyEquipment();
            slotJellyEquipmentNumber = 0;
        }
        PlayerPrefs.Save();
    }

    // Actualiza la información del equipamiento de las jellys cuando hay cambios
    private void UpdateJellyEquipment()
    {
        for (int i = 0; i < 3; i++)
        {
            // Estas variables guardaran el valor total de cada característica
            totalHealth[i] = 0;
            totalAttack[i] = 0;
            totalDefense[i] = 0;
            totalSpeed[i] = 0;
            totalSkill[i] = 0;
            // Comprobación de los cascos
            if (PlayerPrefs.GetInt("helmetJelly" + i) != 0) // Si el slot del casco no está vacío
            {
                helmetsButtons[i].interactable = true;
                helmetsImage[i].enabled = true;
                helmetsImage[i].sprite = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + i)-1].portrait;
                // Se suman las aportaciones del casco
                totalHealth[i] =+ ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + i) - 1].life;
                totalAttack[i] =+ ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + i) - 1].attack;
                totalDefense[i] = + ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + i) - 1].defense;
                totalSpeed[i] = + ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + i) - 1].speed;
                totalSkill[i] = + ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + i) - 1].skill;
            }
            else
            {
                helmetsButtons[i].interactable = false;
                helmetsImage[i].enabled = false;
            }

            // Comprobación de las armaduras
            if (PlayerPrefs.GetInt("armorJelly" + i) != 0)
            {
                armorsButtons[i].interactable = true;
                armorsImage[i].enabled = true;
                armorsImage[i].sprite = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + i)-11].portrait;
                // Se suman las aportaciones de la armadura
                totalHealth[i] += ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + i) - 11].life;
                totalAttack[i] += ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + i) - 11].attack;
                totalDefense[i] += ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + i) - 11].defense;
                totalSpeed[i] += ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + i) - 11].speed;
                totalSkill[i] += ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + i) - 11].skill;
            }
            else
            {
                armorsButtons[i].interactable = false;
                armorsImage[i].enabled = false;
            }

            // Comprobación de las armas
            if (PlayerPrefs.GetInt("weaponJelly" + i) != 0)
            {
                weaponsButtons[i].interactable = true;
                weaponsImage[i].enabled = true;
                weaponsImage[i].sprite = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + i) - 21].portrait;
                // Se suman las aportaciones del arma
                totalHealth[i] += ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + i) - 21].life;
                totalAttack[i] += ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + i) - 21].attack;
                totalDefense[i] += ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + i) - 21].defense;
                totalSpeed[i] += ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + i) - 21].speed;
                totalSkill[i] += ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + i) - 21].skill;
            }
            else
            {
                weaponsButtons[i].interactable = false;
                weaponsImage[i].enabled = false;
            }

            
            // Comprobación de las jellys
            if (PlayerPrefs.GetInt("jellyCombat" + i) != 0)
            {
                jellysImage[i].sprite = ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + i) - 1].portrait;
            }
            else
            {
                jellysImage[i].enabled = false;
            }
        }
    }

    // Actualiza la información del inventario
    private void UpdateInventory()
    {
        for (int j = 0; j < slotsButtons.Length; j++)           // Recorre el inventario
        {
            if (PlayerPrefs.GetInt("inventoryObject" + j) != 0) // Si no está vacío
            {
                slotsButtons[j].interactable = true;            // Activa el botón
                slotsImages[j].enabled = true;                  // Activa la imagen
                // Dependiendo de su "ID" pone la imagen correspondiente
                if (PlayerPrefs.GetInt("inventoryObject" + j) < 11)
                {
                    slotsImages[j].sprite = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("inventoryObject" + j) - 1].portrait;
                }
                else if (PlayerPrefs.GetInt("inventoryObject" + j) >= 11 && PlayerPrefs.GetInt("inventoryObject" + j) < 21)
                {
                    slotsImages[j].sprite = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("inventoryObject" + j) - 11].portrait;
                }
                else if (PlayerPrefs.GetInt("inventoryObject" + j) >= 21 && PlayerPrefs.GetInt("inventoryObject" + j) < 45)
                {
                    slotsImages[j].sprite = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("inventoryObject" + j) - 21].portrait;
                }
                else if (PlayerPrefs.GetInt("inventoryObject" + j) >= 45 && PlayerPrefs.GetInt("inventoryObject" + j) < 51)
                {
                    slotsImages[j].sprite = ScriptableObjectsContainer.publicMaterialsData[PlayerPrefs.GetInt("inventoryObject" + j) - 45].materialSprite;
                }
            }
            else                                                // Si está vacío
            {
                slotsButtons[j].interactable = false;           // Lo desactiva
                slotsImages[j].enabled = false;                 // Y oculta la imagen
            }
        }
    }

    // Mueve el panel de opciones al botón correspondiente
    void ActivateOptionsPanel(Button buttonReference)
    {
        // Cuando pulsa otro botón estando el panel activo
        if (optionsPanel.transform.position != buttonReference.transform.position + new Vector3(0, 35, 0) && optionsPanel.activeSelf) // Si no estaba en la posición que debe
        {
            optionsPanel.transform.position = buttonReference.transform.position + buttonReference.transform.up;  // Se recoloca
        }
        // Cuando se pulsa un botón pero el panel está oculto
        else if (!optionsPanel.activeSelf && optionsPanel.transform.position != buttonReference.transform.position + buttonReference.transform.up)
        {
            optionsPanel.transform.position = buttonReference.transform.position + buttonReference.transform.up;
            optionsPanel.SetActive(true);
        }
        // Si el panel está en su sitio pero vuelve a pulsar el mismo botón
        else if (optionsPanel.activeSelf && optionsPanel.transform.position == buttonReference.transform.position + buttonReference.transform.up)
        {
            optionsPanel.SetActive(false);
        }
        // Si el botón está desactivado pero ya está en su sitio
        else if (!optionsPanel.activeSelf && optionsPanel.transform.position == buttonReference.transform.position + buttonReference.transform.up)
        {
            optionsPanel.SetActive(true);
        }
        else
        {
            optionsPanel.SetActive(false);
        }
    }

    // Muestra las características del objeto. Esto se ejecuta con un Trigger Event poner el ratón encima
    public void ShowTooltip(int numberSlot)
    {
        int[] jellySkills = new int[5];     // Habilidades de combate (vida[0], velocidad[1], ataque[2], defensa[3], habilidad[4])
        int[] helmetSkills = new int[5];    // Aportaciones del casco
        int[] armorSkills = new int[5];     // Aportaciones de la armadura
        int[] weaponSkills = new int[5];    // Aportaciones del arma
        int[] caracteristics = new int [5]; // Guarda todas las características para mostrarlas en conjunto
        int textIndex = 0;
        skillName[3].text = "";             // Nombre del 4  valor para el caso en el que se muetre el de la jelly
        skillValue[3].text = "";            // Valor 4 para el caso en el que se muetre el de la jelly
        skillName[4].text = "";             // Nombre del 5 valor para el caso en el que se muetre el de la jelly
        skillValue[4].text = "";            // Valor 5 para el caso en el que se muetre el de la jelly
        if (numberSlot < 0 && numberSlot > -4 && PlayerPrefs.GetInt("helmetJelly" + (-(numberSlot) - 1)) != 0)            // Información de los cascos equipado
        {
            helmetSkills[0] = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + (-(numberSlot) - 1)) - 1].life;   // Las operaciones que hay dentro del PlayerPrefs son conversiones del "ID" del objeto para poder identificarlo en su array correspondiente
            helmetSkills[1] = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + (-(numberSlot) - 1)) - 1].speed;
            helmetSkills[2] = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + (-(numberSlot) - 1)) - 1].attack;
            helmetSkills[3] = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + (-(numberSlot) - 1)) - 1].defense;
            helmetSkills[4] = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + (-(numberSlot) - 1)) - 1].skill;
            caracteristics = helmetSkills;
        }
        else if (numberSlot < -3 && numberSlot > -7 && PlayerPrefs.GetInt("armorJelly" + (-(numberSlot) - 4)) != 0)     // Información de las armaduras equipadas
        {
            armorSkills[0] = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + (-(numberSlot) - 4)) - 11].life;
            armorSkills[1] = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + (-(numberSlot) - 4)) - 11].speed;
            armorSkills[2] = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + (-(numberSlot) - 4)) - 11].attack;
            armorSkills[3] = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + (-(numberSlot) - 4)) - 11].defense;
            armorSkills[4] = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + (-(numberSlot) - 4)) - 11].skill;
            caracteristics = armorSkills;
        }
        else if (numberSlot < -6 && numberSlot > -10 && PlayerPrefs.GetInt("weaponJelly" + (-(numberSlot) - 7)) != 0)   // Información de las armas equipadas
        {
            weaponSkills[0] = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + (-(numberSlot) - 7)) - 21].life;
            weaponSkills[1] = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + (-(numberSlot) - 7)) - 21].speed;
            weaponSkills[2] = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + (-(numberSlot) - 7)) - 21].attack;
            weaponSkills[3] = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + (-(numberSlot) - 7)) - 21].defense;
            weaponSkills[4] = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + (-(numberSlot) - 7)) - 21].skill;
            caracteristics = weaponSkills;
        }
        else if (numberSlot < -9 && PlayerPrefs.GetInt("jellyCombat" + (-(numberSlot)-10)) != 0)                        // Información de las jellys
        {
            jellySkills[0] = ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + (-(numberSlot) - 10)) - 1].life + totalHealth[(-(numberSlot) - 10)];
            jellySkills[1] = ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + (-(numberSlot) - 10)) - 1].speed + totalSpeed[(-(numberSlot) - 10)];
            jellySkills[2] = ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + (-(numberSlot) - 10)) - 1].attack + totalAttack[(-(numberSlot) - 10)];
            jellySkills[3] = ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + (-(numberSlot) - 10)) - 1].defense + totalDefense[(-(numberSlot) - 10)];
            jellySkills[4] = ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + (-(numberSlot) - 10)) - 1].skill + totalSkill[(-(numberSlot) - 10)];
            caracteristics = jellySkills;
        }
        else if (numberSlot >= 0 && PlayerPrefs.GetInt("inventoryObject" + numberSlot) != 0)                            // Información de los slots del inventario
        {
            if (PlayerPrefs.GetInt("inventoryObject" + numberSlot) < 11 && PlayerPrefs.GetInt("inventoryObject" + numberSlot) > 0)
            {
                helmetSkills[0] = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-1].life;
                helmetSkills[1] = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-1].speed;
                helmetSkills[2] = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-1].attack;
                helmetSkills[3] = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-1].defense;
                helmetSkills[4] = ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-1].skill;
                caracteristics = helmetSkills;
            }
            else if (PlayerPrefs.GetInt("inventoryObject" + numberSlot) >= 11 && PlayerPrefs.GetInt("inventoryObject" + numberSlot) < 21)
            {
                armorSkills[0] = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-11].life;
                armorSkills[1] = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-11].speed;
                armorSkills[2] = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-11].attack;
                armorSkills[3] = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-11].defense;
                armorSkills[4] = ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-11].skill;
                caracteristics = armorSkills;
            }
            else if (PlayerPrefs.GetInt("inventoryObject" + numberSlot) >= 21 && PlayerPrefs.GetInt("inventoryObject" + numberSlot) < 45)
            {
                weaponSkills[0] = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-21].life;
                weaponSkills[1] = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-21].speed;
                weaponSkills[2] = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-21].attack;
                weaponSkills[3] = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-21].defense;
                weaponSkills[4] = ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("inventoryObject" + numberSlot)-21].skill;
                caracteristics = weaponSkills;
            }
        }
        else
        {
            skillName[0].text = ""; // Si está vacío se anula
        }

        // Muestra las características que no sean nulas
        for (int i = 0; i < caracteristics.Length; i++)
        {
            if (caracteristics[i] != 0)
            {
                if (caracteristics[i] < 0)
                {
                    skillValue[textIndex].color = Color.red;        // Si resta lo pone en rojo
                }
                else
                {
                    skillValue[textIndex].color = Color.darkGreen;  // Si aporta lo pone en verde
                }
                // Actualiza la información
                skillName[textIndex].text = ScriptableObjectsContainer.combatSkillName[i];
                skillValue[textIndex].text = caracteristics[i].ToString();
                textIndex++;
            }
        }

        if (skillName[0].text != "" && PlayerPrefs.GetInt("inventoryObject" + numberSlot) < 45)
        {
            informationObjectPanel.SetActive(true); // Si no es un material y tampoco está vacío
        }
    }

    // Oculta las características
    public void HideTooltip()
    {
        informationObjectPanel.SetActive(false);    // Al quitar el ratón oculta el panel
    }

    //Vacía la equipación de las jellys al inventario
    public void EmptyEquipment()
    {
        for (int i = 0; i< 3; i++)                                      // Recorre las tres jellys
        {
            if (PlayerPrefs.GetInt("helmetJelly" + i) != 0)             // Si no está vacío
            {
                for (int j = 0; j < slotsButtons.Length;j++)            // Recorre el inventario
                {
                    if (PlayerPrefs.GetInt("inventoryObject" + j) == 0) // Si hay espacio lo mete
                    {
                        PlayerPrefs.SetInt("inventoryObject" + j, PlayerPrefs.GetInt("helmetJelly" + i));
                        PlayerPrefs.SetInt("helmetJelly" + i, 0);
                        PlayerPrefs.SetInt("inventoryAmount", PlayerPrefs.GetInt("inventoryAmount") + 1);
                        break;
                    }
                }
            }
            if (PlayerPrefs.GetInt("armorJelly" + i) != 0)
            {
                for (int j = 0; j < slotsButtons.Length; j++)
                {
                    if (PlayerPrefs.GetInt("inventoryObject" + j) == 0)
                    {
                        PlayerPrefs.SetInt("inventoryObject" + j, PlayerPrefs.GetInt("armorJelly" + i));
                        PlayerPrefs.SetInt("armorJelly" + i, 0);
                        PlayerPrefs.SetInt("inventoryAmount", PlayerPrefs.GetInt("inventoryAmount") + 1);
                        break;
                    }
                }
            }
            if (PlayerPrefs.GetInt("weaponJelly" + i) != 0)
            {
                for (int j = 0; j < slotsButtons.Length; j++)
                {
                    if (PlayerPrefs.GetInt("inventoryObject" + j) == 0)
                    {
                        PlayerPrefs.SetInt("inventoryObject" + j, PlayerPrefs.GetInt("weaponJelly" + i));
                        PlayerPrefs.SetInt("weaponJelly" + i, 0);
                        PlayerPrefs.SetInt("inventoryAmount", PlayerPrefs.GetInt("inventoryAmount") + 1);
                        break;
                    }
                }
            }
        }
        // Actualiza la información en pantalla
        UpdateJellyEquipment();
        UpdateInventory();
    }

    // Guarda los materiales en sus respectivos contadores y vuelve al menú
    public void BackToMainMenu()
    {
        for (int i = 1; i < 11; i++)
        {
            if (PlayerPrefs.GetInt("currentLevel") > PlayerPrefs.GetInt("highScore" + i))
            {
                for (int j = i; j < 11; j++)
                {
                    PlayerPrefs.SetInt("highScore" + j + 1, PlayerPrefs.GetInt("highScore" + j));
                }
                PlayerPrefs.SetInt("highScore" + i, PlayerPrefs.GetInt("currentLevel"));
                break;
            }
        }

        for (int i = 0; i < 20; i++) // Recorre el inventario
        {
            if (PlayerPrefs.GetInt("inventoryObject" + i) >= 45) // Si es un material
            {
                PlayerPrefs.SetInt(ScriptableObjectsContainer.nombresPlayerPrefsItem[PlayerPrefs.GetInt("inventoryObject" + i) - 45], PlayerPrefs.GetInt(ScriptableObjectsContainer.nombresPlayerPrefsItem[PlayerPrefs.GetInt("inventoryObject" + i) - 45]) + 1);
                PlayerPrefs.SetInt("inventoryObject" + i, 0);
            }
        }
        PlayerPrefs.SetInt("jellysPointsAmount", PlayerPrefs.GetInt("jellysPointsAmount") + PlayerPrefs.GetInt("jellysPointsAmountEarned"));
        PlayerPrefs.SetInt("coinsAmount", PlayerPrefs.GetInt("coinsAmount") + PlayerPrefs.GetInt("coinsAmountEarned"));
        PlayerPrefs.SetInt("coinsAmountEarned", 0);
        PlayerPrefs.SetInt("jellysPointsAmountEarned", 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene("MainMenu");
    }

    // Pasa al siguiente nivel
    public void NextLevel()
    {
        PlayerPrefs.SetInt("currentLevel", PlayerPrefs.GetInt("currentLevel") + 1);
        SceneManager.LoadScene("GamePlay");
    }
}