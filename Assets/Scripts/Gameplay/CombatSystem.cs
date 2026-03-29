using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatSystem : MonoBehaviour
{
    /* Scriptable Object*/
    public CharacterData characterData;             // Datos del personaje

    /* Scripts */
    public GamePlayManager gamePlayManager;         // Acceso al script que controla el combate
    
    /* Objetos*/
    public GameObject lifebar;                      // GameObject de la barra de vida del Jelly, para poder asegnarle la barra de vida desde GamePlayManager
    
    /* Sliders */
    [HideInInspector] public Slider lifeBarSlider;  // Barra de vida, lo oculto en el inspector para evitar problemas con el editor
    public Slider speedometer;

    /* Animator */
    [SerializeField] Animator animator;             // Animator del personaje

    /* Audio Source */
    [SerializeField] AudioSource audioSource;       // Audio source del personaje
    
    /* Audio Clip*/
    [SerializeField] AudioClip[] characterClips = new AudioClip[4]; // Sonidos del personaje (hit[0], muerte[1], fallo[2], tocado[3])

    public int life;                                // Puntos de vida. En esta variable se calculará el total de la vida teniendo en cuenta lo que aporta el equipamiento
    public int speed;                               // Velocidad de ataque. En esta variable se calculará el total de la vida teniendo en cuenta lo que aporta el equipamiento
    public int attack;                              // Daño producido. En esta variable se calculará el total de la vida teniendo en cuenta lo que aporta el equipamiento
    public int defense;                             // Resistencia al ataque del enemigo. En esta variable se calculará el total de la vida teniendo en cuenta lo que aporta el equipamiento 
    public int skill;                               // Probabilidad de esquivar el ataque. En esta variable se calculará el total de la vida teniendo en cuenta lo que aporta el equipamiento
    public int jellyNumber;                         // Indica su posición en la alineación del equipo
    int totalAttack;                                // Ataque total es el resultado de calcular el ataque del personaje con la defensa del enemigo
    int enemyChoosed;                               // Variable que se usará para decidir a qué enemigo atacará
    float timeToWalk;                               // Variable que controla el movimiento de la Jelly en el menú principal
    float finishWalk;                               // Tiempo aleatorio en el que terminará de andar la jelly
    float moveSpeedX;                               // Variable aleatoria que definirá la velocidad de movimiento en el eje X
    float moveSpeedY;                               // Variable aleatoria que definirá la velocidad de movimiento en el eje X
    bool animFinished = true;                       // Controla si ha terminado la animación de ataque
    bool attackFinished = true;                     // Controla la recolocación de la jelly al terminar de atacar
    
    Vector2 originalPosition;                       // Guarda la posición de origen de la jelly

    private void Start()
    {
        // Guarda la información de la jelly para poder operar sin modificar los datos originales
        originalPosition = transform.localPosition;
        life = characterData.life;
        speed = characterData.speed;
        attack = characterData.attack;
        defense = characterData.defense;
        skill = characterData.skill;

        moveSpeedX = Random.Range(-0.001f, 0.002f);          // Velocidad aleatoria en el eje X
        moveSpeedY = Random.Range(-0.001f, 0.002f);          // Velocidad aleatoria en el eje Y

        // Si está en la escena del combate
        if (lifebar)
        {
            lifeBarSlider = lifebar.GetComponent<Slider>();  // Se recoge el slider de la barra de vida
            lifeBarSlider.maxValue = life;                   // Se pone como valor máximo la vida total

            // Si el personaje es un slime
            if (tag == "enemy")
            {
                lifebar.transform.SetParent(transform);      // Se pone la barra de vida con él para que se mueva junto al slime
                speedometer.transform.SetParent(transform);  // Error de NullReference
                enemyChoosed = Random.Range(0, gamePlayManager.jellysList.Count - 1);   // Elige a un enemigo
                lifeBarSlider.value = lifeBarSlider.maxValue;// Se pone la vida al valor máximo
            }
            // Si el personaje es una jelly
            else
            {
                if (PlayerPrefs.GetInt("jellyHelth" + jellyNumber) != 0)    // Si había recibido daño anteriormente
                {
                    life = PlayerPrefs.GetInt("jellyHelth" + jellyNumber);  // Se actualiza la vida
                    lifeBarSlider.value = life;
                    lifebar.SetActive(true);
                }
                else
                {
                    lifeBarSlider.value = lifeBarSlider.maxValue;// Se pone la vida al valor máximo
                }
                enemyChoosed = Random.Range(0, gamePlayManager.enemysList.Count - 1);   // Elige a un enemigo
            }
            speedometer.maxValue = 27 - speed;
            speedometer.gameObject.SetActive(true);             // Se activa el contador de la velocidad correspondiente
        }
        // En caso de que esté en el menú principal
        else
        {
            finishWalk = Random.Range(0, 5);             // Define un tiempo aleatorio para que la jelly pare de andar
        }
    }

    private void Update()
    {
        // Si está el combate empezado
        if (life > 0 && lifebar && Time.timeScale == 1)
        {
            speedometer.value  += Time.deltaTime; // Corre el tiempo
            // Si el personaje es un slime y hay jellys para atacar
            if (tag == "enemy" && gamePlayManager.jellysList.Count > 0)
            {
                // Si el enemigo que ya tenía está fuera de la cantidad de jellys, es porque esa jelly a muerto
                if (enemyChoosed > gamePlayManager.jellysList.Count-1)
                {
                    enemyChoosed = Random.Range(0, gamePlayManager.jellysList.Count-1); // Por lo que elige a otro enemigo
                }
                // Si el enemigo elegido sigue, se mueve hacia él
                else if(animFinished)
                {
                    transform.position = Vector3.Lerp(transform.position, gamePlayManager.jellysList[enemyChoosed].transform.position,Time.deltaTime/15);
                }
            }

            // Cuando llega el momento de atacar
            if (speedometer.value >= speedometer.maxValue)
            {
                speedometer.value = 0;          // Reinicia el contador
                animFinished = false;           // Empieza la animación
                animator.SetTrigger("attack");  // Animación de atacar
                attackFinished = false;         // Está atacando
                
                // Aquí hay una separación porque usan listas distintas de enemigos. Las jellys usan enemyList y los slimes jellysList
                // Si es una jelly y hay enemigos
                if (tag != "enemy" && gamePlayManager.enemysList.Count > 0)
                {
                    // Si el enemigo elegido a muerto
                    if (enemyChoosed > gamePlayManager.enemysList.Count - 1)// Como las jellys no se mueven no necesitan tener una referencia siempre. Por lo que la comprobación de que el enemigo elegido sigue vivo se puede hacer ahora
                    {
                        enemyChoosed = Random.Range(0, gamePlayManager.enemysList.Count - 1);
                    }

                    // Cálculo del daño total producido
                    totalAttack = attack - gamePlayManager.enemysList[enemyChoosed].GetComponent<CombatSystem>().defense;
                    // Si el ataque es mayor que su defensa y el enemigo no lo esquiva
                    if (totalAttack > 0 && (Random.Range(0, 11) > gamePlayManager.enemysList[enemyChoosed].GetComponent<CombatSystem>().skill)) 
                    {
                        gamePlayManager.enemysList[enemyChoosed].GetComponent<Animator>().SetTrigger("attacked");           // Activa la animación de herido
                        
                        // Si el enemigo no tiene la barra de vida activada porque no ha recibido daño
                        if (!gamePlayManager.enemysList[enemyChoosed].GetComponent<CombatSystem>().lifebar.activeSelf)
                        {
                            gamePlayManager.enemysList[enemyChoosed].GetComponent<CombatSystem>().lifebar.SetActive(true);  // La muestra
                        }
                        // Quita la vida, actualiza la barra y muestra el texto con el daño probocado
                        gamePlayManager.enemysList[enemyChoosed].GetComponent<CombatSystem>().life -= totalAttack;
                        gamePlayManager.enemysList[enemyChoosed].GetComponent<CombatSystem>().lifeBarSlider.value = gamePlayManager.enemysList[enemyChoosed].GetComponent<CombatSystem>().life;
                        gamePlayManager.enemysList[enemyChoosed].GetComponent<CombatSystem>().ShowDamage(totalAttack, gamePlayManager.enemysList[enemyChoosed].gameObject.transform.position);
                    }
                    // Si no lo consigue
                    else
                    {
                        gamePlayManager.enemysList[enemyChoosed].GetComponent<CombatSystem>().ShowDamage(totalAttack, gamePlayManager.enemysList[enemyChoosed].gameObject.transform.position); // Muestra "Miss"
                    }
                }
                // Si es un slime y hay enemigos
                else if (tag == "enemy" && gamePlayManager.jellysList.Count > 0)
                {
                    // Cálculo del daño total producido
                    totalAttack = attack - gamePlayManager.jellysList[enemyChoosed].GetComponent<CombatSystem>().defense;
                    // Si el ataque es mayor que su defensa y el enemigo no lo esquiva
                    if (totalAttack > 0 && (Random.Range(0, 11) > gamePlayManager.enemysList[enemyChoosed].GetComponent<CombatSystem>().skill))
                    {
                        // Si el enemigo no tiene la barra de vida activada porque no ha recibido daño
                        if (!gamePlayManager.jellysList[enemyChoosed].GetComponent<CombatSystem>().lifebar.activeSelf)
                        {
                            gamePlayManager.jellysList[enemyChoosed].GetComponent<CombatSystem>().lifebar.SetActive(true);
                        }
                        // Quita la vida, actualiza la barra y muestra el texto con el daño probocado
                        gamePlayManager.jellysList[enemyChoosed].GetComponent<CombatSystem>().life -= totalAttack;
                        gamePlayManager.jellysList[enemyChoosed].GetComponent<CombatSystem>().lifeBarSlider.value = gamePlayManager.jellysList[enemyChoosed].GetComponent<CombatSystem>().life;
                        gamePlayManager.jellysList[enemyChoosed].GetComponent<CombatSystem>().ShowDamage(totalAttack, gamePlayManager.jellysList[enemyChoosed].gameObject.transform.position);
                    }
                    // Si no lo consigue
                    else
                    {
                        gamePlayManager.jellysList[enemyChoosed].GetComponent<CombatSystem>().ShowDamage(totalAttack, gamePlayManager.jellysList[enemyChoosed].gameObject.transform.position); // Muestra "Miss"
                    }
                }
            }

            // Si ha reminado de atacar y es una jelly, se recoloca en su posición original
            if (attackFinished && tag != "enemy" && transform.position != new Vector3 (originalPosition.x,originalPosition.y))
            {
                transform.position = Vector3.Lerp(transform.position, originalPosition, Time.deltaTime);
            }
        }
        // Si muere
        else if (life <= 0)
        {
            // Se ocultan la barra de vida y el contador de velocidad
            speedometer.gameObject.SetActive(false);
            lifebar.gameObject.SetActive(false);

            // Si es una jelly
            if (tag != "enemy")
            {
                JellyDeath();
            }
            // Si es un slime
            else
            {
                // Si no estaba muerto (para evitar que se ejecute varias veces, ya que hay que esperar a que el slime haga la animación y de el material)
                if (animator.GetBool("death") != true)
                {
                    animator.SetBool("death", true);                // Se señala que ha muerto
                    gamePlayManager.enemysList.Remove(gameObject);  // Se elimina de la lista de enemigos
                    EnemyLoot();                                    // Se da el material
                    if (gamePlayManager.enemysList.Count == 0)      // Si ya no ha slimes
                    {
                        gamePlayManager.GameOver("Victory");        // Gana
                    }
                }
            }
        }
        // Si está en el menú
        else if (life > 0 && !lifebar && Time.timeScale == 1)
        {
            timeToWalk += Time.deltaTime; //Corre el temporizador
            
            // Cuando empiece otra vez se vuelven a elegir las velocidades
            if (timeToWalk <= 1)
            {
                moveSpeedX = Random.Range(-0.003f, 0.003f) ;
                moveSpeedY = Random.Range(-0.003f, 0.003f);
            }

            // Si le toca caminar
            if (timeToWalk >= finishWalk && timeToWalk <= 10 && (moveSpeedY != 0 && moveSpeedX != 0))
            {
                animator.SetBool("isWalk", true);

                // Limite de la posición en Y
                if (transform.localPosition.y <= 2 || transform.localPosition.y > 5.3f)
                {
                    moveSpeedY = -moveSpeedY;
                }

                // Limete de la posición en X
                if (transform.localPosition.x >= -1.7f || transform.localPosition.x <= -12.5f)
                {
                    moveSpeedX = -moveSpeedX;
                }

                // Desplazamiento
                transform.localPosition = new Vector2(transform.localPosition.x + moveSpeedX, transform.localPosition.y + moveSpeedY);
            }
            // Si debe terminar de caminar
            else if (timeToWalk > 10)
            {
                // Se reinicia todo
                moveSpeedY = 0;
                moveSpeedX = 0;
                finishWalk = Random.Range(0, 5);
                animator.SetBool("isWalk", false);
                timeToWalk = 0;
            }
        }
    }

    // Preparación del loot del slime muerto
    public void EnemyLoot()
    {
        // Suma el dienro
        PlayerPrefs.SetInt("coinsAmountEarned", PlayerPrefs.GetInt("coinsAmountEarned") + characterData.coins);
        PlayerPrefs.SetInt("jellysPointsAmountEarned", PlayerPrefs.GetInt("jellysPointsAmountEarned") + characterData.jellysPoints);
        
        // Probabilidad de que de un objeto
        int randomItem = Random.Range(0, 11);
        if (randomItem < 6)
        {
            gamePlayManager.ShowMaterial(randomItem, transform.position);
        }
    }

    // Comportamiento del texto del daño recibido
    public void ShowDamage(int amount, Vector3 position)
    {
        GameObject text = Instantiate(gamePlayManager.damageTextPrefab, position, Quaternion.identity, gamePlayManager.canvas.transform); // Instancia el texto en el personaje que recibe daño
        
        // Si hace daño
        if (amount > 0)
        {
            text.GetComponent<DamageTextScript>().SetText(amount.ToString());
        }
        else
        {
            text.GetComponent<DamageTextScript>().SetText("Miss");
        }
        // Posición y tamaño de aparición aleatoria
        Vector3 offset = new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(0.5f, 1f), 0);
        text.transform.position = position + offset;
        text.GetComponent<TextMeshProUGUI>().fontSize = Random.Range(35, 50);
    }

    // Muerte de la jelly
    void JellyDeath()
    {
        // Muere una Jelly
        PlayerPrefs.SetInt("jellysAmount", PlayerPrefs.GetInt("jellysAmount") - 1); // Hay una jelly menos
        PlayerPrefs.SetInt("jellyCombat" + jellyNumber, 0);                         // Se vacía su espacio en la alineación
        PlayerPrefs.SetInt("jellyHelth" + jellyNumber, 0);                          // Se restaura la vida
        
        // Se pasa su equipamiento al loot para gestionarlo antes de ir al inventario
        if (PlayerPrefs.GetInt("helmetJelly" + jellyNumber) != 0)
        {
            for (int i = 0; i < 20; i++)
            {
                if (PlayerPrefs.GetInt("objectsEarned" + i) == 0)
                {
                    PlayerPrefs.SetInt("objectsEarned" + i, PlayerPrefs.GetInt("helmetJelly" + jellyNumber));
                    PlayerPrefs.SetInt("helmetJelly" + jellyNumber, 0);
                    break;
                }
            }
        }

        if (PlayerPrefs.GetInt("armorJelly" + jellyNumber) != 0)
        {
            for (int i = 0; i < 20; i++)
            {
                if (PlayerPrefs.GetInt("objectsEarned" + i) == 0)
                {
                    PlayerPrefs.SetInt("objectsEarned" + i, PlayerPrefs.GetInt("armorJelly" + jellyNumber));
                    PlayerPrefs.SetInt("armorJelly" + jellyNumber, 0);
                    break;
                }
            }
        }
        if (PlayerPrefs.GetInt("weaponJelly" + jellyNumber) != 0)
        {
            for (int i = 0; i < 20; i++)
            {
                if (PlayerPrefs.GetInt("objectsEarned" + i) == 0)
                {
                    PlayerPrefs.SetInt("objectsEarned" + i, PlayerPrefs.GetInt("weaponJelly" + jellyNumber));
                    PlayerPrefs.SetInt("weaponJelly" + jellyNumber, 0);
                    break;
                }
            }
        }
        GetComponent<SpriteRenderer>().enabled = false; // Oculta la jelly
        gamePlayManager.jellysList.Remove(gameObject);  // Lo elimina de la lista
        // Si no hay más jellys pierde
        if (gamePlayManager.jellysList.Count == 0)
        {
            gamePlayManager.GameOver("Defeat");
        }
        Destroy(gameObject);
    }

    // Si el slime llega a la jelly
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Mata a la jelly
        if (collision.gameObject.tag == "enemy" && transform.position == new Vector3(originalPosition.x, originalPosition.y))
        {
            GetComponent<Collider2D>().enabled = false;
            JellyDeath();
        }
    }

    /* Animation Events */

    // Empieza la recolocación de la jelly
    public void Recolocation()
    {
        attackFinished = true;
    }

    // Explota el slime al morir
    public void Explosion()
    {
        gameObject.GetComponent<SpriteRenderer>().enabled = false;
    }

    // Muere el slime al terminar de explotar
    public void Death()
    {
        Destroy(gameObject);
    }

    // Actica el sonido de golpe
    public void HitSound()
    {
        audioSource.clip = characterClips[0];
        audioSource.Play();
    }

    // Reproduce el sonido de muerte
    public void DeathSound()
    {
        audioSource.clip = characterClips[1];
        audioSource.Play();
    }

    // Reproduce el sonido de toque
    public void TouchSound()
    {
        audioSource.clip = characterClips[3];
        audioSource.Play();
    }

    // Termina la animación de ataque
    public void AnimationFinished() { 
        animFinished = true;
    }
}