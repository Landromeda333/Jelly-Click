using UnityEngine;

//# Este script contiene los datos de los objetos (cascos, armaduras y armas) #//
[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    /* Datos generales*/
    public Sprite portrait;         // Sprite del objeto
    public string category;         // Categoría del objeto
    public string itemName;         // Nombre del objeto
    public int priceToBuy;          // Precio del objeto

    /* Características de combate*/
    public int life;                // Vida que aporta el objeto
    public int speed;               // Velocidad que aporta el objeto
    public int attack;              // Ataque que aporta el objeto
    public int defense;             // Defensa que aporta el objeto
    public int skill;               // Habilidad que aporta el objeto

    /* Elementos necesarios para su creación */
    public Sprite mintSprite;       // Sprite de las hojas de menta
    public int mintLeaves;          // Cantidad necesaria

    public Sprite liquoriceSprite;  // Sprite del regaliz
    public int liquorice;           // Cantidad necesaria

    public Sprite sweetCoalSprite;  // Sprite del carbón dulce
    public int sweetCoal;           // Cantidad necesaria

    public Sprite steelSprite;      // Sprite del metal crudo
    public int steel;               // Cantidad necesaria

    public Sprite woodSprite;       // Sprite de la madera
    public int wood;                // Cantidad necesaria

    public Sprite leavesSprite;     // Sprite del follaje
    public int leaves;              // Cantidad necesaria
}