using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using System.Collections.Generic;

public class PauseMenuUI : MonoBehaviour
{
    public Slider MasterVolumeSlider;
    public Slider SFXVolumeSlider;
    public Slider MusicVolumeSlider;
    public AudioMixer audioMixer;
    public Toggle fullScreenToggle;
    public TMP_Dropdown resolutionDropdown;

    public void Start()
    {
        // Set our sliders based on the game values
        SetSlidersFromVolumes();
        // Set our dropdown based on our resolution
        SetDropdownFromResolution();
        // Set toggle based on if we are fullscreen or not
        SetFullscreenToggle();
        // Initialize the resolution dropdown
        InitializeResolutionDropdown();
    }


    public void QuitGame()
    {
#if UNITY_EDITOR
        // Quit the game
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Quit the game
        Application.Quit();
#endif
    }

    public void ResumeGame()
    {
        GameManager.instance.UnpauseGame();
    }

    public void SetSlidersFromVolumes()
    {
        float temp;
        audioMixer.GetFloat("MasterVolume", out temp);
        MasterVolumeSlider.SetValueWithoutNotify(Mathf.Pow(10.0f, temp / 20.0f));


        audioMixer.GetFloat("MusicVolume", out temp);
        MusicVolumeSlider.SetValueWithoutNotify(Mathf.Pow(10.0f, temp / 20.0f));



       audioMixer.GetFloat("SFXVolume", out temp);
       SFXVolumeSlider.SetValueWithoutNotify(Mathf.Pow(10.0f, temp / 20.0f));



    }

    public void SetVolumesFromSliders ()
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(MasterVolumeSlider.value) * 20 );


        audioMixer.SetFloat("MusicVolume", Mathf.Log10(MusicVolumeSlider.value) * 20);


        audioMixer.SetFloat("SFXVolume", Mathf.Log10(SFXVolumeSlider.value) * 20);


    }

    public void InitializeResolutionDropdown()
    {

        List<string> resolutionStrings = new List<string>();
        foreach (Resolution resolution in Screen.resolutions)
        {
            string resolutionText = resolution.width + " x " + resolution.height + " ( " + resolution.refreshRateRatio + " Hz )";
            resolutionStrings.Add(resolutionText);
        }
        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(resolutionStrings);
    }

    public void SetFullscreenToggle()
    {
        if (Screen.fullScreen)
        {
            fullScreenToggle.isOn = true;
        } else
        {
            fullScreenToggle.isOn = false;
        }
    }

    public void SetResolutionFromDropdown ()
    {
        FullScreenMode fullScreenMode;
        
        if (fullScreenToggle.isOn)
        {
            fullScreenMode = FullScreenMode.ExclusiveFullScreen;
        } else
        {
            fullScreenMode = FullScreenMode.Windowed;
        }


        Screen.SetResolution(Screen.resolutions[resolutionDropdown.value].width,
                             Screen.resolutions[resolutionDropdown.value].height,
                             fullScreenMode,
                             Screen.resolutions[resolutionDropdown.value].refreshRateRatio);
    }


    public void SetDropdownFromResolution()
    {
        // Find the index in Screen.resolutions that matches our current resolution
       int currentResolutionIndex = 0;
       for (int i = 0; i < Screen.resolutions.Length; i++)
        {
            if (Screen.resolutions[i].height == Screen.currentResolution.height
                  && Screen.resolutions[i].width == Screen.currentResolution.width)
            {
                currentResolutionIndex = i;
                break;
            }
        } 

       // Set the dropdown value to that index
        resolutionDropdown.SetValueWithoutNotify(currentResolutionIndex);
    }



}
