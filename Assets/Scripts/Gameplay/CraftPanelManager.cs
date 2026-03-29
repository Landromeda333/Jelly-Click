using UnityEngine;

//# Este script se encarga del comportamiento de la ventana y de dar la información necesaria a los paneles para mostrar la información correcta#//
public class CraftPanelManager : MonoBehaviour
{
    /* Scripts */
    [SerializeField] UIController uIController;                     // Acceso al script de la UI
    [SerializeField] CraftPanelsUpdate[] craftPanelsUpdate = new CraftPanelsUpdate[3];

    /* Objetos */
    [SerializeField] GameObject craftPanel;                         // Panel de construcción de objetos
    [SerializeField] GameObject itemsAmountPanel;                   // Panel que muestra las cantidades de los materiales que posee el jugador
    [SerializeField] GameObject[] buttonArrow = new GameObject[2];  // Botones que mueven la información en los paneles
    [SerializeField] GameObject tutorialPrefab;

    /* Canvas */
    [SerializeField] Canvas canvas;                                 // Canvas para instanciar el tutorial

    public int itemsAmount = 10;                                    // Cantidad predeterminada de la cantidad de objetos que hay en la ventana de construcción

    int index = 0;                                                  // Marca el orden en el que se muestran las jellys en la ventana de compra de jellys
    string actualSection;                                           // Sección en la que se encuentra en la ventana de construcción

    /* Métodos */

    // Abre la ventana del Taller
    public void OpenCraftPanel()
    {
        // Si es la primera vez que accede a esa ventana pone un tutorial
        if (PlayerPrefs.GetInt("craftOpened") == 0)
        {
            Instantiate(tutorialPrefab, new Vector2(-7.55f,3.97f), Quaternion.identity, canvas.transform);
        }
        craftPanel.SetActive(true);         // Activa la ventana
        itemsAmountPanel.SetActive(true);   // Activa el panel que muestra la cantidad de materiales
        SectionChoosed("helmet");           // Actualiza la ventana con la categoría correspondiente
        index = 0;                          // Se inicia el Index
        buttonArrow[1].SetActive(true);     // Y activa la flecha derecha por si ha sido desactivada por llegar al final de los objetos
    }

    // Cambiar de objeto en la ventana de construcción
    public void ChangeCraftToBuy(GameObject button)
    {
        // Pulsa el botón izquierdo
        if (button.name == "PanelLeft")
        {
            if (!buttonArrow[1].activeSelf)     // Si el botón derecho estaba desactivado por haber llegado al final
            {
                buttonArrow[1].SetActive(true); // Se activa
            }
            index--;                            // Se reduce el index para actualizar la información
            if (index - 1 < 0)                  // Si ha llegado al principio
            {
                button.SetActive(false);        // Se oculta la flecha
            }
        }
        // Pulsa el botón derecho
        else if (button.name == "PanelRight")
        {
            if (!buttonArrow[0].activeSelf)
            {
                buttonArrow[0].SetActive(true);
            }
            index++;
            if ((index + 1) >= (itemsAmount - 2))//Si ha llegado al final
            {
                button.SetActive(false);
            }
        }
        SectionChoosed(actualSection);          // Se actualiza la información de la ventana
    }

    // Actualiza la información de la ventana del Taller
    public void SectionChoosed(string actSect)
    {
        if (actualSection != actSect)           // Si la sección actual es diferente a la anterior, es porque se ha cambiado de sección
        {
            index = 0;                          // Se reinicia el Index
            actualSection = actSect;            // Se actualiza la sección
            buttonArrow[0].SetActive(false);    // Se desactiva la flecha de la izquierda porque está en el principio
            buttonArrow[1].SetActive(true);     // Se activa la derecha por si estaba desactivada por haber llegado al final antes de cambiar de categoría
            switch (actSect)                    // Como hay distintas cantidades de objetos de cada tipo se cambia para poder usarlo en la actualización de la información en cada panel en CraftPanelsUpdate
            {
                case "helmet":
                    itemsAmount = ScriptableObjectsContainer.publicHelmetsData.Length;
                    break;
                case "armor":
                    itemsAmount = ScriptableObjectsContainer.publicArmorsData.Length;
                    break;
                case "weapon":
                    itemsAmount = ScriptableObjectsContainer.publicWeaponsData.Length;
                    break;
            }
        }

        foreach (CraftPanelsUpdate panelUpdate in craftPanelsUpdate)// Se actualiza la información de cada panel
        {
            panelUpdate.UpdateItemPanel(index, actSect);
            index++;
        }
        index -= craftPanelsUpdate.Length;      // Se reajusta el index para que vaya de uno en uno
    }
}