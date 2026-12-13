using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class Tooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public string message;
    public TooltipManager tooltipManager;

    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        
        TooltipManager._instance.SetAndShowToolTip(message);
        //tooltipManager.SetCursor();
    }

    public void OnPointerExit(PointerEventData pointerEventData)
    {
        TooltipManager._instance.HideToolTip();
        tooltipManager.alreadyActive = false;
    }
}