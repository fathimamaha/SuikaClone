

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NextImageRenderer : MonoBehaviour
{
    public static NextImageRenderer Instance { get; private set; }

    [Serializable]
    public struct TierSprite
    {
        public int tier;
        public Sprite sprite;
    }

    [SerializeField] private Image targetImage;
    [SerializeField] private List<TierSprite> tierSprites = new();

    private Dictionary<int, Sprite> _byTier;

    private void Awake()
    {
        Instance = this;

        _byTier = new Dictionary<int, Sprite>();
        foreach (var item in tierSprites)
        {
            if (item.sprite != null)
                _byTier[item.tier] = item.sprite;
        }

        SetTier(0);

    }

    public void SetTier(int tier)
    {
        if (_byTier.TryGetValue(tier, out Sprite nextSprite))
        {
            targetImage.sprite = nextSprite;
            targetImage.gameObject.SetActive(true);
        }
    }
}