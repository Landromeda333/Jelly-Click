using UnityEngine;

//# Este script hace de "PlayerPref" para tener los datos de los ScriptableObjects a mano siempre #//
public class ScriptableObjectsContainer : MonoBehaviour
{
    /* Scriptable Object */
    public static CharacterData[] publicCharacterData = new CharacterData[12];  // Variable en la que los demás scripts podran coger los datos de las jellys
    public static CharacterData[] publicEnemyData = new CharacterData[4];       // Variable en la que los demás scripts podran coger los datos de los slimes
    public static ItemData[] publicHelmetsData;                                 // Variable en la que los demás scripts podran coger los datos de los cascos
    public static ItemData[] publicArmorsData;                                  // Variable en la que los demás scripts podran coger los datos de las armaduras
    public static ItemData[] publicWeaponsData;                                 // Variable en la que los demás scripts podran coger los datos de las armas
    public static MaterialData[] publicMaterialsData;                           // Variable en la que los demás scripts podran coger los datos de los materiales

    [SerializeField] CharacterData[] characterData = new CharacterData[12];     // Datos de las jellys (manzana[0], fresa[1], uva[2], osito[3], flan[4], chocolate[5], pata de gato[6], serpiente[7], tiburón[8], sushi[9], leche[10], mundo[11])
    [SerializeField] CharacterData[] enemyCharacterData = new CharacterData[4]; // Datos de las jellys (slimeVerde[0], slimeAzul[1], slimeRojo[2], slimeJefe[3])
    [SerializeField] ItemData[] helmets = new ItemData[10];                     // Datos de los cascos
    [SerializeField] ItemData[] armors = new ItemData[10];                      // Datos de las armaduras
    [SerializeField] ItemData[] weapons = new ItemData[24];                     // Datos de las armas
    [SerializeField] MaterialData[] materials = new MaterialData[6];            // Datos de los materiales

    [HideInInspector] public static readonly string[] nombresPlayerPrefsUpgrades = { "damagePerClickLevel", "maxSpeed" }; // Nombre de los PlayerPrefs de los niveles de las mejoras
    [HideInInspector] public static readonly string[] nombresPlayerPrefsItem = { "mintLeavesAmount", "liquoriceAmount", "sweetCoalAmount", "steelAmount", "woodAmount", "leavesAmount" }; // Nombres de los PlayerPrefs de las cantidades de materiales
    [HideInInspector] public static readonly string[] combatSkillName = { "Vida", "Velocidad", "Ataque", "Defensa", "Habilidad" }; // Nombre de las características de los personajes

    public static readonly string[] itemsCategory = { "helmet", "armor", "weapon" };// Nombre de las categorías de los objetos

    // Cuando el juego inicia se da accesibilidad a los datos a todos los scripts para que los puedan usar
    private void Awake()
    {
        publicHelmetsData = helmets;
        publicArmorsData = armors;
        publicWeaponsData = weapons;
        publicCharacterData = characterData;
        publicEnemyData = enemyCharacterData;
        publicMaterialsData = materials;
        DontDestroyOnLoad(gameObject);
    }
}