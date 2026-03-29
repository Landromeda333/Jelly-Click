using UnityEngine;

//# Este script se encarga del comportamiento de los paneles de información en el tutorial #//
public class TutorialPanelManagement : MonoBehaviour
{
    [SerializeField] GameObject[] panel;            //Paneles de información del tutorial correspondiente

    int index = 0;                                  // Indice para recorrer el array y pasar al sigiente panel

    private void OnEnable()
    {
        panel[index].SetActive(true);               // Activa el primer panel
    }

    private void Update()
    {
        if (Input.anyKeyDown)                       // Si pulsa cualquier tecla
        {
            if (index+1 < panel.Length)             // Si puede pasar al siguiente panel
            {
                index++;
                panel[index - 1].SetActive(false);  // Desactiva el anterior
                panel[index].SetActive(true);       // Activa el que toca

            }
            else                                    // Si no, es porque a terminado
            {
                switch (gameObject.name)            // Según el tutorial que sea, se señala que ya ha pasado por el tutorial
                {
                    case "MainMenuPanel(Clone)":
                        PlayerPrefs.SetInt("initialized", 2);
                        break;
                    case "JellyShopPanel(Clone)":
                        PlayerPrefs.SetInt("jellyShopOpened", 1);
                        break;
                    case "CraftPanel(Clone)":
                        PlayerPrefs.SetInt("craftOpened", 1);
                        break;
                    case "ShopPanel(Clone)":
                        PlayerPrefs.SetInt("shopOpened", 1);
                        break;
                    case "FirstCombatPanel(Clone)":
                        PlayerPrefs.SetInt("FirstCombat", 1);
                        break;
                    case "InventoryPanel(Clone)":
                        PlayerPrefs.SetInt("inventoryOpened", 1);
                        break;
                    case "LootPanel(Clone)":
                        PlayerPrefs.SetInt("firstLoot", 1);
                        break;
                }
                PlayerPrefs.Save();
                Destroy(gameObject);                // Destruye el tutorial porque ya no hace falta más
            }
        }
    }
}