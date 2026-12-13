using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.InputSystem;

public class TooltipManager : MonoBehaviour
{
    public static TooltipManager _instance;
  

    public TextMeshProUGUI textComponent;
    public bool alreadyActive = false;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = true;
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (alreadyActive == false)
        {
            alreadyActive = true;
            transform.position = Mouse.current.position.ReadValue();
        }
        
    }
    public void SetCursor()
    {
        transform.position = Mouse.current.position.ReadValue();
    }

    public void SetAndShowToolTip(string message)
    {
        alreadyActive = true;
        gameObject.SetActive(true);
        textComponent.text = message;
    }

    public void HideToolTip()
    {
        alreadyActive = false;
        gameObject.SetActive(false);
        textComponent.text = string.Empty;
    }
}