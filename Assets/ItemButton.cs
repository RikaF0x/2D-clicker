using System;
using UnityEngine;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour
{
    [SerializeField] private Button thisBtn;
    [SerializeField] private SpriteClicker spriteClicker;
    [SerializeField] private float maxHealth;
    [SerializeField] private float objScore;
    [SerializeField] private Sprite sprite;
    [SerializeField] private InformationObject inf;
    [SerializeField] private float price;
    private void Awake()
    {
        thisBtn.onClick.AddListener(ChangeStats);
    }

    private void ChangeStats()
    {
        if (inf.Score > price)
        {
            spriteClicker.ChangeStat(maxHealth, objScore);
            spriteClicker.ChangeImage(sprite);
            inf.Score -= price;
        }
    }
    
}
