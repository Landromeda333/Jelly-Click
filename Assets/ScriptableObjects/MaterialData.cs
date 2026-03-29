using UnityEngine;

[CreateAssetMenu(fileName = "MaterialData", menuName = "Scriptable Objects/MaterialData")]
// Datos sobre los materiales
public class MaterialData : ScriptableObject
{
    public Sprite materialSprite;   // Sprite del material
    public string materialName;     // Nombre del material
    public int materialPrice;       // Precio del material en la tienda
}