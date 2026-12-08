using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PlayerXP : MonoBehaviour
{
    public static float xp = 0f;
    public int lvl = 1;
    private float lvlProgress = 0f;

    public Scrollbar XPBar;
    public TMP_Text XPCounter;
    public TMP_Text LevelTracker;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        xp = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        lvlProgress = xp / 5;
        if (lvlProgress >= 1f)
        {
            xp = 0f;
            lvl++;
        }
        LevelTracker.text = "Lvl " + lvl.ToString();
        XPBar.size = lvlProgress;
        XPCounter.text = "XP: "+xp.ToString();

        PlayerAttack.dmg = 5 + (lvl * 5);
    }
}
