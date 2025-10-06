using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class textchangecolour : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Text OptionText;
    public Color32 messageon;
    public Color32 messageoff;

    public void OnPointerEnter(PointerEventData eventData)
    {
        OptionText.color = messageon;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        OptionText.color = messageoff;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
