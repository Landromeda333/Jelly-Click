using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//# Este script maneja el comportamiento de la UI en general en el menú principal y parte en la escena de combate#//
public class UIController : MonoBehaviour
{
    /* GameObjects */
    [SerializeField] GameObject tutorialPrefab;                             // Panel del tutorial
    [SerializeField] GameObject pauseButton;                                // Botón de pausa
    [SerializeField] GameObject pauseSection;                               // Sección de pausa
    [SerializeField] GameObject settingsSection;                            // Sección de ajustes
    [SerializeField] GameObject recordsPanel;                               // Panel de los records
    [SerializeField] GameObject buttonPlay;                                 // Botón que cambia a la escena de Gamplay
    [SerializeField] GameObject buttonPlayCombat;                           // Botón que da comienzo a la batalla
    [SerializeField] GameObject[] buttonsPanel = new GameObject[6];         // Botones en conjunto (jellys & hammerButtons[0], shop[1], playButton[2], recordButton[3], pauseButton[4], inventorybutton[5])
    [SerializeField] GameObject[] materialNameObject= new GameObject[6];    // Nombre que se muestra al poner el ratón encima de los materiales en el panel que muestra la cantidad de materiales que posee el jugador
    public GameObject[] windows = new GameObject[4];                        // Ventanas del juego (jellys[0], craft[1], shop[2], pausa[3])
    public GameObject[] clouds = new GameObject[2];                         // Nuves del fondo
    public GameObject itemsAmountPanel;                                     // Panel que muestra la cantidad de materiales que se posee
    public GameObject upgradesLevels;                                       // Panel que muestra los niveles de las mejoras
    public GameObject gameOverPanel;                                        // Panel de la escena de recolección de loot

    /* Textos */
    [SerializeField] TextMeshProUGUI jellysPointsAmountText;                // Cantidad de jellyPoints
    public TextMeshProUGUI coinsAmountText;                                 // Cantidad de monedas
    public TextMeshProUGUI[] materialAmountText = new TextMeshProUGUI[6];   // Cantidad de materiales que tiene el jugador
    public TextMeshProUGUI[] upgradeAmountText = new TextMeshProUGUI[2];    // Nivel de las mejoras que tiene el jugador

    /* Botones */
    [SerializeField] Button[] buttons = new Button[3];                      // Botones individuales del juego (jellys[0], craft[1], shop[2])

    /* Toggle */
    [SerializeField] Toggle[] toggles = new Toggle[3];                      // Toggles del panel de ajustes del sonido

    private void Start()
    {
        Time.timeScale = 1;                                                 // Se reanuda el tiempo por si está parado al haber salido 
        // Si es la primera vez que juega le muestra el tutorial
        if (PlayerPrefs.GetInt("initialized") != 2)
        {
            Instantiate(tutorialPrefab, new Vector2(-7.38f, 3.83f), Quaternion.identity, gameObject.transform);
        }
        
        // Actualización de los textos de las monedas
        jellysPointsAmountText.text = PlayerPrefs.GetInt("jellysPointsAmount").ToString("0");
        coinsAmountText.text = PlayerPrefs.GetInt("coinsAmount").ToString("0");
    }

    // Movimiento de las nubes del fondo
    private void LateUpdate()
    {
        if (Time.timeScale == 1)
        {
            foreach (GameObject cloud in clouds)
            {
                cloud.transform.position = new Vector2(cloud.transform.position.x - 0.003f, cloud.transform.position.y);
                // Reinicio de la posición de la nube
                if (cloud.transform.position.x < -14)
                {
                    cloud.transform.position = new Vector2(0, Random.Range(6, 10));
                }
            }
        }

        // Detector de las jellys
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = Physics2D.OverlapPoint(mousePos);

        // Pulsación sobre las jellys
        if (col != null && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Mouse0)) && Time.timeScale == 1 && col.tag != "enemy")
        {
            col.GetComponent<Animator>().SetTrigger("doTouch"); // Animación de toque
        }
}

    /* Métodos */
    // Cierra la ventana
    public void CloseWindow(int i)
    {
        windows[i].SetActive(false);
        foreach (GameObject buton in buttonsPanel)  // Vuelve a mostrar los botones
        {
            buton.SetActive(true);
        }
        itemsAmountPanel.SetActive(false);
        upgradesLevels.SetActive(false);
    }

    // Quita todos los botones al abrir una ventana
    public void CloseAll()
    {
        foreach (GameObject buton in buttonsPanel)
        {
             buton.SetActive(false);
        }
    }

    // Pausa el juego
    public void PauseGame()
    {
        if (Time.timeScale == 1)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
        foreach (Button button in buttons)
        {
            button.interactable = Time.timeScale == 1;
        }
        foreach (GameObject window in windows)
        {
            window.SetActive(false);
        }
        pauseButton.SetActive(Time.timeScale == 1);
        windows[3].SetActive(Time.timeScale != 1);
    }

    // Abrir ajustes
    public void OpenSettings()
    {
        pauseSection.SetActive(!pauseSection.activeSelf);
        settingsSection.SetActive(!settingsSection.activeSelf);
        if (settingsSection.activeSelf)
        {
            // Actualiza la información según su estado
            if (PlayerPrefs.GetInt("masterSoundStatus") == 1)
            {
                toggles[0].isOn = true;
                toggles[1].interactable = true;
                toggles[2].interactable = true;
            }
            else
            {
                toggles[0].isOn = false;
                toggles[1].interactable = false;
                toggles[2].interactable = false;
            }
            toggles[1].isOn = PlayerPrefs.GetInt("musicSoundStatus") == 1;
            toggles[2].isOn = PlayerPrefs.GetInt("efectsSoundStatus") == 1;
        }
    }

    // Actualizar los números del dinero
    public void UpdateMoney()
    {
        jellysPointsAmountText.text = PlayerPrefs.GetInt("jellysPointsAmount").ToString("0");
        coinsAmountText.text = PlayerPrefs.GetInt("coinsAmount").ToString("0"); ;
    }

    // Muestra el panel de records
    public void ShowRecordPanel()
    {
        recordsPanel.SetActive(!recordsPanel.activeSelf);
    }

    // Acción del botón de jugar en el menú
    public void PlayButtonMainMenu()
    {
        // Para evitar que juegue sin ninguna jelly se comprueba antes
        if (PlayerPrefs.GetInt("jellysAmount") > 0)
        {
            // Inciamos lo necesario
            PlayerPrefs.SetInt("coinsAmountEarned", 0);
            PlayerPrefs.SetInt("jellysPointsAmountEarned", 0);
            PlayerPrefs.SetInt("currentLevel", 1);

            SceneManager.LoadScene("GamePlay"); // Cambia a la escena del combate
        }
    }

    // Lleva a la escena del inventario
    public void OpenInventory()
    {
        SceneManager.LoadScene("Inventory");
    }

    // Muestra el nombre del material al poner el ratón encima del material
    public void ShowItemName(int numberItem)
    {
        materialNameObject[numberItem].SetActive(true);
    }

    // Oculta el nombre del material al quitar el ratón encima del material
    public void HideItemName(int numberItem)
    {
        materialNameObject[numberItem].SetActive(false);
    }

    // Salir del juego
    public void QuitGame()
    {
        Application.Quit();
    }
}