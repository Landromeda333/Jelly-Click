using UnityEngine;

//# Este script crea los PlayerPref #//
public class PlayerPrefsClicker : MonoBehaviour
{
    void Awake()
    {
        if (PlayerPrefs.GetInt("initialized", 0) == 0)          // Comprueba si es la primera vez que se abre
        {
            PlayerPrefs.SetInt("initialized", 1);               // Se actualiza el estado
            PlayerPrefs.SetInt("jellyShopOpened", 0);           // Se actualiza el estado
            PlayerPrefs.SetInt("craftOpened", 0);               // Se actualiza el estado
            PlayerPrefs.SetInt("shopOpened", 0);                // Se actualiza el estado
            PlayerPrefs.SetInt("FirstCombat", 0);               // Se actualiza el estado
            PlayerPrefs.SetInt("inventoryOpened", 0);           // Se actualiza el estado
            PlayerPrefs.SetInt("firstLoot", 0);                 // Se actualiza el estado

            // Estado de Bloqueado(0)/Desbloqueado(1) de cada jelly
            for (int i = 0; i < 12; i++)
            {
                PlayerPrefs.SetInt("jelly" + i, 0);             // Creación de referencias a cada jelly para usarla en la tienda de jellys
            }

            for (int i = 0; i<3;i++)
            {
                PlayerPrefs.SetInt("jellyCombat" + i, 0);       // Alineación de jellys del jugador (cuáles tiene) para ponerlas en la pantalla de combate
                PlayerPrefs.SetInt("jellyHelth"+i,0);           // Guarda la salud de la jelly para el siguiente nivel
                PlayerPrefs.SetInt("helmetJelly"+i,0);          // Guarda los cascos equipados en las jellys
                PlayerPrefs.SetInt("armorJelly" + i,0);         // Guarda las armaduras equipadas en las jellys
                PlayerPrefs.SetInt("weaponJelly" + i,0);        // Guarda las armas equipadas en las jellys
            }

            PlayerPrefs.SetInt("jellysAmount",0);               // Cantidad de jellys tiene (debe coincidir con las "jellyCombat")
            
            /* Economía */
            PlayerPrefs.SetInt("jellysPointsAmount", 100);      // Cantidad de puntos jelly
            PlayerPrefs.SetInt("coinsAmount", 150);             // Cantidad de monedas
            
            /* Materiales */
            PlayerPrefs.SetInt("mintLeavesAmount", 0);          // Cantidad de hojas de menta en inventario
            PlayerPrefs.SetInt("liquoriceAmount", 0);           // Cantidad de regaliz en inventario
            PlayerPrefs.SetInt("sweetCoalAmount", 0);           // Cantidad de carbón dulce en inventario
            PlayerPrefs.SetInt("steelAmount", 0);               // Cantidad de metal crudo en inventario
            PlayerPrefs.SetInt("woodAmount", 0);                // Cantidad de madera en inventario
            PlayerPrefs.SetInt("leavesAmount", 0);              // Cantidad de follaje en inventario

            /* Mejoras */
            PlayerPrefs.SetInt("damagePerClickLevel", 1);       // Nivel de la mejora del daño por click al pulsar sobre el enemigo
            PlayerPrefs.SetInt("maxSpeed", 1);                  // Nivel de la mejora del aumento en la velocidad de la jelly al pulsar sobre ella
            
            for (int i = 1; i < 11; i++)
            {
                PlayerPrefs.SetInt("highScore"+i,1);            // Records de los niveles más altos a los que ha llegado el jugador
            }
            
            PlayerPrefs.SetInt("currentLevel",1);               // Nivel al que corresponde la batalla que toca
            
            PlayerPrefs.SetString("resultGame", "");            // Guarda el resultado de la partida
            
            // Creación de los slots del inventario
            for (int i = 0; i < 20; i++)
            {
                PlayerPrefs.SetInt("inventoryObject" + i, 0);   // Crea los espacios del inventario
                PlayerPrefs.SetInt("objectsEarned" + i, 0);     // Crea los espacios del loot
            }
            PlayerPrefs.SetInt("inventoryAmount", 0);           // Obtiene la cantidad de objetos que tiene el inventario
            
            // Dinero y puntos Jellys ganados tras el combate.
            PlayerPrefs.SetInt("coinsAmountEarned",0);          // Guarda las monedas conseguidas en los combates hasta que vuelve al menú principal
            PlayerPrefs.SetInt("jellysPointsAmountEarned", 0);  // Guarda los puntos jellys conseguidos en los combates hasta que vuelva al menú principal

            // AudioPrefabs
            PlayerPrefs.SetInt("masterSoundStatus", 1);         // Guarda el estado del sonido
            PlayerPrefs.SetInt("musicSoundStatus", 1);          // Guarda el estado de la musica
            PlayerPrefs.SetInt("efectsSoundStatus", 1);         // Guarda el estado de los efectos de sonido
        }
    }
}