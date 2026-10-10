using UnityEngine;
using UnityEngine.UI;

public class ScrollSpell : MonoBehaviour
{
    public SpellType spellType;

    private void Start() {

        Image image = GetComponentInChildren<Image>();

        switch (spellType) {
            case SpellType.Heal:
                image.sprite = CastSpell.Instance.scrollSprites[0];
                break;
            case SpellType.Freeze:
                image.sprite = CastSpell.Instance.scrollSprites[1];
                break;
        }

    }
}
