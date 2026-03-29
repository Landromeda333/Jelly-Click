using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GamePlayManager : MonoBehaviour
{
    /* Scripts */
    [SerializeField] AudioManager audioManager;                     // Acceso al script del control de audio
    
    /* Objetos */
    public GameObject damageTextPrefab;                             // Texto del daño producido
    public GameObject[] materialImagePrefab = new GameObject[6];    // Prefabs de materiales con el script de desvanecimiento
    [SerializeField] GameObject[] jellysSliders = new GameObject[3];// Barras de vida de las jellys(jelly1[0], jelly2[1], jelly3[2])
    [SerializeField] GameObject[] enemysSlider = new GameObject[9]; // Barras de vida de los enemigos
    [SerializeField] GameObject tutorialPrefab;                     // Panel del tutorial
    [SerializeField] GameObject settingsWindow;                     // Ventana de ajustes
    [SerializeField] GameObject pauseButton;                        // Botón de ajustes
    [SerializeField] GameObject pauseSection;                       // Sección de pausa
    [SerializeField] GameObject settingsSection;                    // Sección de ajustes

    /* Sliders */
    [SerializeField] Slider[] jellysSpeedometer = new Slider[3];    // Slider del medidor de velocidad de las jellys
    [SerializeField] Slider[] enemysSpeedometer = new Slider[9];    // Slider del medidor de velocidad de los slimes

    /* Particle System */
    [SerializeField] ParticleSystem clickParticles;                 // Partículas del toque a los personajes

    /* Listas */
    public List<GameObject> enemysList = new List<GameObject>();    // Lista de slimes para que ataquen las jellys
    public List<GameObject> jellysList = new List<GameObject>();    // Lista de jellys para que ataquen los slimes

    /* Canvas */
    public Canvas canvas;                                           // Canvas donde instanciar el tutorial

    /* Toggles */
    [SerializeField] Toggle[] toggles = new Toggle[3];                      // Toggles del panel de ajustes del sonido

    /* Vector 2 */
    //Listas de posiciones para instanciar a los personajes
    Vector2[] jellysPosition = { new Vector2(-5, 1.3f), new Vector2(-5, -0.7f), new Vector2(-5, -2.7f) };
    Vector2[] enemysPosition = { new Vector2(7, 3.1f), new Vector2(7, 1.6f), new Vector2(7, 0.1f), new Vector2(7, -1.4f), new Vector2(7, -2.9f), new Vector2(4, 2.1f), new Vector2(4, 0.6f), new Vector2(4, -0.9f), new Vector2(4, -2.4f) };

    int[] totalLife = new int[3];                                   // Vida total de las jellys
    int[] totalSpeed = new int[3];                                  // Velocidad total de las jellys
    int[] totalAttack = new int[3];                                 // Ataque total de las jellys
    int[] totalDefense = new int[3];                                // Defensa total de las jellys
    int[] totalSkill = new int[3];                                  // Habilidad total de las jellys

    private void Awake()
    {
        // Este for vacía el loot
        for (int i = 0; i < 20; i++)
        {
            PlayerPrefs.SetInt("objectsEarned" + i, 0);
        }

        // Cálculo previo de todas las características totales
        for (int i = 0; i< 3; i++)
        {
            if (PlayerPrefs.GetInt("jellyCombat" + i) != 0)
            {
                totalLife[i] += ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + i) - 1].life;
                totalSpeed[i] += ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + i) - 1].speed;
                totalAttack[i] += ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + i) - 1].attack;
                totalDefense[i] += ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + i) - 1].defense;
                totalSkill[i] += ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + i) - 1].skill;
            }

            if (PlayerPrefs.GetInt("helmetJelly" + i) != 0)
            {
                totalLife[i] += ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + i) - 1].life;
                totalSpeed[i] += ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + i) - 1].speed;
                totalAttack[i] += ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + i) - 1].attack;
                totalDefense[i] += ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + i) - 1].defense;
                totalSkill[i] += ScriptableObjectsContainer.publicHelmetsData[PlayerPrefs.GetInt("helmetJelly" + i) - 1].skill;
            }

            if (PlayerPrefs.GetInt("armorJelly" + i) != 0)
            {
                totalLife[i] += ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + i) - 11].life;
                totalSpeed[i] += ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + i) - 11].speed;
                totalAttack[i] += ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + i) - 11].attack;
                totalDefense[i] += ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + i) - 11].defense;
                totalSkill[i] += ScriptableObjectsContainer.publicArmorsData[PlayerPrefs.GetInt("armorJelly" + i) - 11].skill;
            }

            if (PlayerPrefs.GetInt("weaponJelly" + i) != 0)
            {
                totalLife[i] += ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + i) - 21].life;
                totalSpeed[i] += ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + i) - 21].speed;
                totalAttack[i] += ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + i) - 21].attack;
                totalDefense[i] += ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + i) - 21].defense;
                totalSkill[i] += ScriptableObjectsContainer.publicWeaponsData[PlayerPrefs.GetInt("weaponJelly" + i) - 21].skill;
            }
        }
    }

    private void OnEnable()
    {
        Time.timeScale = 0;                                                                 // Se pausa para que el jugador se prepare
        GameObject character;                                                               // GameObject que guardará al personaje instanciado
        
        //Instancia a las jellys y asigna como enemigos a los malos
        for (int j = 0; j < 3; j++)
        {
            if (PlayerPrefs.GetInt("jellyCombat" + j) != 0)                                 // Si hay una jelly en esa posición
            {
                // Se instancia
                character = Instantiate(ScriptableObjectsContainer.publicCharacterData[PlayerPrefs.GetInt("jellyCombat" + j) - 1].jellyPrefab, jellysPosition[j], Quaternion.identity);
                jellysList.Add(character);                                                  // Se añade a la lista de enemigos de los slimes
                character.GetComponent<CombatSystem>().gamePlayManager = this;              // Se le da la referencia a este script
                character.GetComponent<CombatSystem>().jellyNumber = j;                     // El número de su posición en la alineación
                character.GetComponent<CombatSystem>().lifebar = jellysSliders[j];          // Su barra de vida
                character.GetComponent<CombatSystem>().speedometer = jellysSpeedometer[j];  // Su contador de la velocidad
                character.GetComponent<CombatSystem>().life = totalLife[j];                 // Y se le da sus valores totales
                character.GetComponent<CombatSystem>().speed = totalSpeed[j];
                character.GetComponent<CombatSystem>().attack = totalAttack[j];
                character.GetComponent<CombatSystem>().defense = totalDefense[j];
                character.GetComponent<CombatSystem>().skill = totalSkill[j];
            }
        }

        // Instancia a los enemigos
        if (PlayerPrefs.GetInt("currentLevel")-1 == 0 || PlayerPrefs.GetInt("currentLevel")%10 != 0) // Si no es el primer nivel o un jefe final
        {
            for (int j = 0; j < PlayerPrefs.GetInt("currentLevel") % 10; j++)               // Para que sea cíclico, la cantidad de slimes lo define el resto
            {   
                // Se hace lo mismo que con los slimes
                character = Instantiate(ScriptableObjectsContainer.publicEnemyData[PlayerPrefs.GetInt("currentLevel")%3].jellyPrefab, enemysPosition[j], Quaternion.identity,canvas.transform);
                character.GetComponent<CombatSystem>().gamePlayManager = this;
                character.GetComponent<CombatSystem>().lifebar = enemysSlider[j];
                character.GetComponent<CombatSystem>().speedometer = enemysSpeedometer[j];
                character.GetComponent<CombatSystem>().speedometer.transform.position = character.transform. position + new Vector3(1.25f, -0.1f);
                
                // Se le incrementan las características conforme avance de nivel
                character.GetComponent<CombatSystem>().life += PlayerPrefs.GetInt("currentLevel") * 5;
                character.GetComponent<CombatSystem>().attack += Mathf.RoundToInt(PlayerPrefs.GetInt("currentLevel") * 1.5f);
                character.GetComponent<CombatSystem>().defense += Mathf.RoundToInt(PlayerPrefs.GetInt("currentLevel") * 1.5f);
                enemysList.Add(character);
            }
        }
        // Instancia al jefe
        else if (PlayerPrefs.GetInt("currentLevel")%10 == 0)// Cada 10 niveles aparecerá un jefe
        {
            // Lo mismo que con los slimes
            character = Instantiate(ScriptableObjectsContainer.publicEnemyData[3].jellyPrefab, enemysPosition[6], Quaternion.identity, canvas.transform);
            character.GetComponent<CombatSystem>().gamePlayManager = this;
            character.GetComponent<CombatSystem>().lifebar = enemysSlider[6];
            character.GetComponent<CombatSystem>().speedometer = enemysSpeedometer[6];
            character.GetComponent<CombatSystem>().speedometer.transform.position = character.transform.position + new Vector3(1.5f, -1f);
            character.GetComponent<CombatSystem>().life += PlayerPrefs.GetInt("currentLevel") * 2;
            enemysList.Add(character);
        }

        // Si es la primera vez que combate le aparece el tutorial
        if (PlayerPrefs.GetInt("FirstCombat") == 0)
        {
            Instantiate(tutorialPrefab, Vector3.zero, Quaternion.identity, canvas.transform);
        }
    }

    private void Update()
    {
        // Para detectar sobre qué está pulsando
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D col = Physics2D.OverlapPoint(mousePos);

        // No ha empezado y pulsa uno de esos botones
        if (Time.timeScale == 0 && settingsWindow.activeSelf == false && (Input.GetKey(KeyCode.Space ) || Input.GetKey(KeyCode.Mouse0)) && PlayerPrefs.GetInt("FirstCombat") == 1)
        {
            Time.timeScale = 1; // Inicia la partida
        }

        // Si tiene el cursor sobre un personaje y pulsa una de las teclas
        if (col != null && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Mouse0)) && Time.timeScale ==1)
        {
            clickParticles.transform.position = mousePos;
            clickParticles.Play();                                                  // Activa las partículas

            // Si es un enemigo
            if (col.tag == "enemy" && jellysList.Count > 0)
            {
                // Si tiene la barra oculta y recibe daño por un click
                if (!col.GetComponent<CombatSystem>().lifebar.activeSelf)
                {
                    col.GetComponent<CombatSystem>().lifebar.SetActive(true);
                }
                col.GetComponent<CombatSystem>().life -= PlayerPrefs.GetInt("damagePerClickLevel"); // Quita la vida
                col.GetComponent<CombatSystem>().ShowDamage(PlayerPrefs.GetInt("damagePerClickLevel"),col.transform.position);  // Aparece el texto del daño provocado
                col.GetComponent<CombatSystem>().lifeBarSlider.value = col.GetComponent<CombatSystem>().life;   // Se actualiza la barra
                col.GetComponent<Animator>().SetTrigger("attacked");// Activa la animación de ser atacado
            }
            // Si es una jelly
            else
            {
                col.GetComponent<CombatSystem>().speedometer.value += PlayerPrefs.GetInt("maxSpeed") / 3;   // Se reduce el tiempo de espera entre ataques
                if (col.transform.position.x  <= -5) 
                {
                    col.GetComponent<Animator>().SetTrigger("doTouch"); // Activa la animación del toque
                }
            }
        }
    }

    // Pausar juego
    public void PauseGame()
    {
        if (Time.timeScale == 0)
        {
            Time.timeScale = 1;
        }
        else
        {
            Time.timeScale = 0;
        }
        pauseButton.SetActive(Time.timeScale != 0);
        settingsWindow.SetActive(Time.timeScale == 0);
    }

    // Abre los ajustes
    public void OpenSettings()
    {
        pauseSection.SetActive(!pauseSection.activeSelf);
        settingsSection.SetActive(!settingsSection.activeSelf);
        if (settingsSection.activeSelf)
        {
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

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    /* Métodos */

    // Muestra el material al matar a un slime
    public void ShowMaterial(int materialItemNum, Vector3 position)
    {
        GameObject materialSprite = Instantiate(materialImagePrefab[materialItemNum], position, Quaternion.identity); // Pone el material
        // Guarda el material en el loot
        for (int i = 0; i < 20; i++)
        {
            if (PlayerPrefs.GetInt("objectsEarned" + i) == 0)
            {
                PlayerPrefs.SetInt("objectsEarned" + i, materialItemNum + 45);
                break;
            }
        }
        // Y lo desplaza hacia arriba
        Vector3 offset = new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(0.5f, 1f), 0);
        materialSprite.transform.position = position + offset;
    }

    // Fin de partida
    public void GameOver(string result)
    {
        Time.timeScale = 0;                         // Para el tiempo
        // Guarda la vida para el siguiente combate
        foreach (GameObject jelly in jellysList)
        {
            PlayerPrefs.SetInt("jellyHelth" + jelly.GetComponent<CombatSystem>().jellyNumber, jelly.GetComponent<CombatSystem>().life);
        }
        StartCoroutine(GameOverCorrutine(result));  // Da tiempo a que si el último slime da un material, que se muestre por completo 
    }

    /* Corrutinas */

    // Da tiempo a que si el último slime da un material, que se muestre por completo 
    public IEnumerator GameOverCorrutine(string result)
    {
        PlayerPrefs.SetString("resultGame", result);
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene("RecolectionLoot");
    }
}