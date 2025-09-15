using UnityEngine;
using UnityEngine.UI;

[SerializeField]
    public class CopyedObjectUI : MonoBehaviour
    {
        
        public Text mName;
        public RawImage mImage;

        public void SetName(string newName)
        {
            mName.text = newName;
        }

        public void SetImage(SpriteRenderer image)
        {
            mImage.texture = image.sprite.texture;
            mImage.color = image.color;
        }
    }