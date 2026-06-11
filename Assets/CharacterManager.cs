using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Instance;

    [Header("Слоты одежды")]
    public SpriteRenderer hair;
    public SpriteRenderer shirt;
    public SpriteRenderer pants;
    public SpriteRenderer shoes;

    private void Awake()
    {
        Instance = this;
    }

    public SpriteRenderer GetSlot(ClothesType type)
    {
        switch (type)
        {
            case ClothesType.Hair:  return hair;
            case ClothesType.Shirt: return shirt;
            case ClothesType.Pants: return pants;
            case ClothesType.Shoes: return shoes;
            default: return null;
        }
    }
}