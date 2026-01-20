using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class SkinSelect : MonoBehaviour
{
    public GameObject[] skins;
    public int selectedSkin;
    public Skin[] Characters;

    public Button unlockButton;
    public Text unlocksText;

    private void Awake()
    {

        selectedSkin = PlayerPrefs.GetInt("SelectedSkin", 0);
        foreach (GameObject player in skins)
            player.SetActive(false);

        skins[selectedSkin].SetActive(true);

        foreach(Skin c in Characters)
        {
            if (c.price == 0)
                c.isUnlocked = true;
            else
            {
                c.isUnlocked = PlayerPrefs.GetInt(c.name, 0) == 0 ? false : true;
            }
        }
        UpdateUI();
    }

    public void ChangeNext()
    {
        skins[selectedSkin].SetActive(false);
        selectedSkin++;
        if (selectedSkin == skins.Length)
            selectedSkin = 0;
        skins[selectedSkin].SetActive(true);
        if(Characters[selectedSkin].isUnlocked)
            PlayerPrefs.SetInt("SelectedSkin", selectedSkin);

        UpdateUI();
    }
    public void ChangePrevious()
    {
        skins[selectedSkin].SetActive(false);
        selectedSkin--;
        if (selectedSkin == -1)
            selectedSkin = skins.Length -1;
        skins[selectedSkin].SetActive(true);
        if (Characters[selectedSkin].isUnlocked)
            PlayerPrefs.SetInt("SelectedSkin", selectedSkin);
        UpdateUI();
    }

    public void UpdateUI()
    {
        unlocksText.text = "Unlocks: " + PlayerPrefs.GetInt("NumberOfUnlocks", 0);
        if (Characters[selectedSkin].isUnlocked == true)
            unlockButton.gameObject.SetActive(false);
        else
        {
            unlockButton.GetComponentInChildren<Text>().text = "Price: " + Characters[selectedSkin].price;
            if (PlayerPrefs.GetInt("NumberOfUnlocks", 0)< Characters[selectedSkin].price)
            {
                unlockButton.gameObject.SetActive(true);
                unlockButton.interactable = false;
            }
            else
            {
                unlockButton.gameObject.SetActive(true);
                unlockButton.interactable = true;
            }

        }
    }

    public void Unlock()
    {
        int unlocks = PlayerPrefs.GetInt("NumberOfUnlocks", 0);
        int price = Characters[selectedSkin].price;
        PlayerPrefs.SetInt("NumberOfUnlocks", unlocks - price);
        PlayerPrefs.SetInt(Characters[selectedSkin].name, 1);
        PlayerPrefs.SetInt("SelectedUnlocks", selectedSkin);
        Characters[selectedSkin].isUnlocked = true;

        UpdateUI();
    }
    
}
