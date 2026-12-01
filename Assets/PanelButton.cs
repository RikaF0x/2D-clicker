using System;
using UnityEngine;
using UnityEngine.UI;

public class PanelButton : MonoBehaviour
{
    [SerializeField] private Button btn;
    [SerializeField] private GameObject mygm;

    private void Awake()
    {
        btn.onClick.AddListener(onclck);
    }

    private void onclck()
    {
        mygm.SetActive(!mygm.activeSelf);
    }
}
