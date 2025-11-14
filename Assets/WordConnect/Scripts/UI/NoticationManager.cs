using BBG;
using UnityEngine;
using UnityEngine.UI;

public class NoticationManager : MonoBehaviour
{
    public bool notificationsEnabled = true;
    public Sprite notificationOn;
    public Sprite notificationOff;
    private Image notiImage;

    private void Start()
    {
        notiImage = gameObject.GetComponent<Image>();
        if (!PlayerPrefs.HasKey("Notifications")){
            EnableNotifications();
        }
        notificationsEnabled = PlayerPrefs.GetInt("Notifications") == 0 ? false : true;
        Debug.Log(notificationsEnabled);
        if (notificationsEnabled)
        {
            notiImage.sprite = notificationOn;
        }
        else
        {
            notiImage.sprite = notificationOff;
        }
    }

    public void ToggleNotifications()
    {
        notificationsEnabled = !notificationsEnabled;

        if (notificationsEnabled)
        {
            EnableNotifications();
        }
        else
        {
            DisableNotification();
        }
    }

    private void EnableNotifications()
    {
        notiImage.sprite = notificationOn;
        PlayerPrefs.SetInt("Notifications", 1);
        PlayerPrefs.Save();
    }
    private void DisableNotification()
    {
        notiImage.sprite = notificationOff;
        PlayerPrefs.SetInt("Notifications", 0);
        PlayerPrefs.Save();
    }
}
