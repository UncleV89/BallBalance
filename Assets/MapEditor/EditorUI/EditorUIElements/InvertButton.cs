using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InvertButton : MonoBehaviour
{
    private Image icon;
    public Sprite normalState;
    public Sprite invertState;

    private void Awake()
    {
        icon = GetComponent<Image>();
    }

    public void InvertState()
    {
        EditorInput.invertState = !EditorInput.invertState;
        if (EditorInput.invertState)
        {
            icon.sprite = invertState;
        }
        else
        {
            icon.sprite = normalState;
        }
    }
}
