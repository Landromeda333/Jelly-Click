using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeData", menuName = "Scriptable Objects/UpgradeData")]
// Datos sobre las mejoras
public class UpgradeData : ScriptableObject
{
    public Sprite upgradeSprite;// Imagen de la mejora
    public string upgradeName;  // Nombre de la mejora
    public int upgradePrice;    // Precio de la mejora en la tienda
}