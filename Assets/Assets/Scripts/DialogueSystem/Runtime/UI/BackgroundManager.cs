
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BackgroundManager : MonoBehaviour
{
    [Serializable]
    public class BackgroundEntry
    {
        public string backgroundName;
        public Sprite backgroundSprite;
    }

    [Header("Background Display")]
    [SerializeField] private Image backgroundImage;

    [Header("Available Backgrounds")]
    [SerializeField] private List<BackgroundEntry> backgrounds = new();

    public void ChangeBackground(string backgroundName)
    {
        BackgroundEntry background = backgrounds.Find(
            entry => entry.backgroundName == backgroundName
        );

        if (background == null)
        {
            Debug.LogWarning(
                $"Background '{backgroundName}' was not found!"
            );

            return;
        }

        if (backgroundImage == null)
        {
            Debug.LogError("Background Image is not assigned!");
            return;
        }

        backgroundImage.sprite = background.backgroundSprite;

        Debug.Log($"Background changed to: {backgroundName}");
    }
}
