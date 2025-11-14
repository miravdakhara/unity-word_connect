using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WordConnect;

public class ChangeMainBackground : MonoBehaviour
{
    public Image background;

    public ScrollRect scrollRect;

    void Start()
    {
        scrollRect.verticalNormalizedPosition = 0f;
    }

    public void ClickOnImage()
    {
        Sprite sprite = gameObject.GetComponent<Image>().sprite;
        if (sprite != null)
        {
            background.sprite = sprite;
            UIController.Instance.mainBackgroundSprite = sprite;
            if (UIController.Instance.backgroundCopy != null)
            {
                UIController.Instance.backgroundCopy.sprite = sprite;
            }
        }
    }

}
