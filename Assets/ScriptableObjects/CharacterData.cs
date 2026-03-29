using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Scriptable Objects/CharacterData")]
// Este ScriptableObject define la información de los personajes, tanto jellys como enemigos
public class CharacterData : ScriptableObject
{
    /* Datos generales */           
    public Sprite portrait;         // Sprite del personaje
    public GameObject jellyPrefab;  // Prefab del personaje
    public int jellyNumber;         // Número de la jelly (como un DNI)
    public string characterName;    // Nombre del personaje
    public int priceForUnlock;      // Precio para desbloquear la jelly
    public int priceToBuy;          // Precio para comprar la jelly

    /* Características de combate */
    public int life;                // Vida del personaje
    public int speed;               // Velocidad de ataque del personaje
    public int attack;              // Daño que hace el personaje
    public int defense;             // Resistencia al ataque enemigo
    public int skill;               // Capacidad de esquivar el ataque enemigo

    /* Equipamiento */
    public ItemData helmet;         // Datos del casco equipado
    public ItemData armor;          // Datos de la armadura equipada
    public ItemData weapon;         // Datos del arma equipada

    /* Recompensas por vencer al slime*/
    public int coins;               // Monedas
    public int jellysPoints;        // Puntos jellys
}