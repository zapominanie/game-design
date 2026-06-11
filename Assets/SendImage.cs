using UnityEngine;
using UnityEngine.UI;

public class SendImage : MonoBehaviour
{
    public ClothesType clothesType;
    private bool activated;

    private void Start()
    {
        // Вешаем клик автоматически через код
        GetComponent<Button>().onClick.AddListener(ChangeImage);
    }

    public void ChangeImage()
    {
        SpriteRenderer target = CharacterManager.Instance.GetSlot(clothesType);
        if (target == null)
        {
            Debug.Log("Слот не найден для типа: " + clothesType);
            return;
        }

        if (!activated)
        {
            target.sprite = GetComponent<Image>().sprite;
            activated = true;
            Debug.Log("Надели: " + clothesType);
        }
        else
        {
            target.sprite = null;
            activated = false;
            Debug.Log("Сняли: " + clothesType);
        }
    }
}