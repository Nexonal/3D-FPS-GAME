using System;
using UnityEngine;
using TMPro;

public class UImanager : MonoBehaviour
{

    [SerializeField] private TMP_Text ammoText;

    public void UpdateAmmo(int ammo, int reserveAmmo)
    {
        ammoText.text = ammo + " / " + reserveAmmo;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
