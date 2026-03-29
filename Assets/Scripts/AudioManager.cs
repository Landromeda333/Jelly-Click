using UnityEngine;
using UnityEngine.UI;

//# Este script maneja el audio #//
public class AudioManager : MonoBehaviour
{
    /* Audio Sources */
    public AudioSource musicSounds;                         // Audio source que reproduce la música de fondo
    public AudioSource efectsSounds;                        // Audio source que reproduce los efectos de sonido

    /* Audio Clip */
    public AudioClip[] audioClips = new AudioClip[7];       // Clips (buttonClick[0], cancelSound[1], clickMenu/inventoryClick[2], craftSound[3], buyJelly[4], jellyTouch[5], useCoins[6], unlockJelly[7])
    /* Audio Listener */
    [SerializeField] AudioListener audioListener;           // Audio Listener para dejar de escuchar todo

    /* Toggle */
    [SerializeField] Toggle[] soundOptions = new Toggle[3]; // Toggles de los ajustes de sonido

    private void Start()
    { 
        // Al iniciar se configura todo según cómo se había dejado todo anteriormente
        if (PlayerPrefs.GetInt("masterSoundStatus") == 1)
        {
            audioListener.enabled = true;
        }
        else
        {
            audioListener.enabled = false;
        }

        if (PlayerPrefs.GetInt("musicSoundStatus") == 1)
        {
            musicSounds.mute = false;
        }
        else
        {
            musicSounds.mute = true;
        }

        if (PlayerPrefs.GetInt("efectsSoundStatus") == 1)
        {
            efectsSounds.mute = false;
        }
        else
        {
            efectsSounds.mute = true;
        }
    }

    /* Métodos */

    // Reproduce el sonido cuando pulsa un toggle de los ajustes del sonido
    public void ClickMenuSound(Toggle toggle)
    {
        if (toggle.isOn)
        {
            CancelClose();
            return;
        }
        efectsSounds.clip = audioClips[2];
        efectsSounds.Play();
    }

    // Reproduce el sonido cuando se cierra una ventana, quita un toggle o elimina un objeto
    public void CancelClose()
    {
        efectsSounds.clip = audioClips[1];
        efectsSounds.Play();
    }

    // Reproduce el sonido cuando compra un material/mejora o vende una jelly
    public void BuyOrSell()
    {
        efectsSounds.clip = audioClips[6];
        efectsSounds.Play();
    }

    // Reproduce el sonido cuando pulsa un botón
    public void ClickSound()
    {
        efectsSounds.clip = audioClips[0];
        efectsSounds.Play();
    }

    // Reproduce el sonido cuando pulsa un botón del equipamiento de las jellys
    public void InventoryClick()
    {
        efectsSounds.clip = audioClips[2];
        efectsSounds.Play();
    }

    // Reproduce el sonido cuando pcompra un equipamiento
    public void CraftItem()
    {
        efectsSounds.clip = audioClips[3];
        efectsSounds.Play();
    }

    // Reproduce el sonido cuando pulsa una jelly
    public void TouchJelly()
    {
        efectsSounds.clip = audioClips[5];
        efectsSounds.Play();
    }

    // Mueta todo
    public void MuteAll(Toggle toggle)
    {
        if (!toggle.isOn)   // Mute
        {
            audioListener.enabled = false;
            PlayerPrefs.SetInt("masterSoundStatus", 0);
            soundOptions[1].interactable = false;
            soundOptions[2].interactable = false;
        }
        else
        {
            PlayerPrefs.SetInt("masterSoundStatus", 1);
            audioListener.enabled = true;
            soundOptions[1].interactable = true;
            soundOptions[2].interactable = true;
        }
        PlayerPrefs.Save();
    }

    // Mutea la música
    public void MuteMusic(Toggle toggle)
    {
        if (!toggle.isOn)   // Mute
        {
            musicSounds.mute = true;
            PlayerPrefs.SetInt("musicSoundStatus", 0);
        }
        else
        {
            musicSounds.mute = false;
            PlayerPrefs.SetInt("musicSoundStatus", 1);
        }
        PlayerPrefs.Save();
    }

    // Mutea los efectos de sonido
    public void MuteEfeects(Toggle toggle)
    {
        if (!toggle.isOn)   // Mute
        {
            efectsSounds.mute = true;
            PlayerPrefs.SetInt("efectsSoundStatus", 0);
        }
        else
        {
            efectsSounds.mute = false;
            PlayerPrefs.SetInt("efectsSoundStatus", 1);
        }
        PlayerPrefs.Save();
    }
}