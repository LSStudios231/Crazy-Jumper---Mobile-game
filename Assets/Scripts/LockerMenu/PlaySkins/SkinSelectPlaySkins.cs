using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkinSelectPlaySkins : MonoBehaviour
{
    public GameObject[] skins01;
    public int selectedSkin01;
    public Skin01[] Characters01;

    public Button unlockButton01;
    public Text pointsText01;

    private void Awake()
    {

        selectedSkin01 = PlayerPrefs.GetInt("SelectedSkin", 0);
        foreach (GameObject player in skins01)
            player.SetActive(false);

        skins01[selectedSkin01].SetActive(true);

        foreach (Skin01 c in Characters01)
        {
            if (c.price01 == 0)
                c.isUnlocked01 = true;
            else
            {
                c.isUnlocked01 = PlayerPrefs.GetInt(c.name01, 0) == 0 ? false : true;
            }
        }
        UpdateUI();
    }

    public void ChangeNext()
    {
        skins01[selectedSkin01].SetActive(false);
        selectedSkin01++;
        if (selectedSkin01 == skins01.Length)
            selectedSkin01 = 0;
        skins01[selectedSkin01].SetActive(true);
        if (Characters01[selectedSkin01].isUnlocked01)
            PlayerPrefs.SetInt("SelectedSkin", selectedSkin01);

        UpdateUI();
    }
    public void ChangePrevious()
    {
        skins01[selectedSkin01].SetActive(false);
        selectedSkin01--;
        if (selectedSkin01 == -1)
            selectedSkin01 = skins01.Length - 1;
        skins01[selectedSkin01].SetActive(true);
        if (Characters01[selectedSkin01].isUnlocked01)
            PlayerPrefs.SetInt("SelectedSkin", selectedSkin01);
        UpdateUI();
    }

    public void UpdateUI()
    {
        pointsText01.text = "Points: " + PlayerPrefs.GetInt("NumberOfPoints", 0);
        if (Characters01[selectedSkin01].isUnlocked01 == true)
            unlockButton01.gameObject.SetActive(false);
        else
        {
            unlockButton01.GetComponentInChildren<Text>().text = "Price: " + Characters01[selectedSkin01].price01;
            if (PlayerPrefs.GetInt("NumberOfPoints", 0) < Characters01[selectedSkin01].price01)
            {
                unlockButton01.gameObject.SetActive(true);
                unlockButton01.interactable = false;
            }
            else
            {
                unlockButton01.gameObject.SetActive(true);
                unlockButton01.interactable = true;
            }

        }
    }

    public void Unlock()
    {
        int points = PlayerPrefs.GetInt("NumberOfPoints", 0);
        int price = Characters01[selectedSkin01].price01;
        PlayerPrefs.SetInt("NumberOfPoints", points - price);
        PlayerPrefs.SetInt(Characters01[selectedSkin01].name01, 1);
        PlayerPrefs.SetInt("SelectedSkin", selectedSkin01);
        Characters01[selectedSkin01].isUnlocked01 = true;

        UpdateUI();
    }
}
