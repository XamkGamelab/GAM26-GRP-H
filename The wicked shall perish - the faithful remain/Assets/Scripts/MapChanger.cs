using UnityEngine;
using UnityEngine.UI;

public class MapChanger : MonoBehaviour
{
    public Image map;
    public Sprite[] images;

     private int currentIndex = 0;
    public void NextImage()
    {
        currentIndex++;

        if (currentIndex >= images.Length)
        {
            currentIndex = 0;
        }

        UpdateImage();
    }

    public void PreviousImage()
    {
        currentIndex--;

        if (currentIndex < 0)
        {
            currentIndex = images.Length - 1;
        }

        UpdateImage();
    }

    void Start()
    {
        UpdateImage();
    }

    void UpdateImage()
    {
        if (images.Length > 0)
        {
            map.sprite = images[currentIndex];
        }
    }
}
