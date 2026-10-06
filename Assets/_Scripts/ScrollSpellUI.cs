using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollSpellUI : MonoBehaviour
{
    private HorizontalLayoutGroup layoutGroup;
    [SerializeField] private GameObject scrollPrefab;
    public List<ScrollSpell> scrolls = new List<ScrollSpell>();

    private void Awake() {
        layoutGroup = GetComponent<HorizontalLayoutGroup>();
    }

    private void OnEnable() {
        CastSpell.Instance.OnScrollChange += OnScrollChange;
    }

    private void OnDisable() {
        CastSpell.Instance.OnScrollChange -= OnScrollChange;
    }

    private void OnScrollChange(SpellType spellType, ScrollUI scrollUI) {
        switch (scrollUI) {
            case ScrollUI.Add:
                print("Adding scroll");
                GameObject scroll = Instantiate(scrollPrefab);
                ScrollSpell spell = scroll.GetComponent<ScrollSpell>();
                scroll.transform.SetParent(layoutGroup.transform, false);
                scrolls.Add(spell);
                //add logic to change sprite based on spell type
                break;
            case ScrollUI.Remove:
                //find scroll in the list with the same input spell type
                //remove from the list and destroy
                ScrollSpell removedScroll = UsedScroll(scrolls, spellType);

                scrolls.Remove(UsedScroll(scrolls, spellType));
                //Destroy(removedScroll.gameObject);
                break;
        }
    }

    private ScrollSpell UsedScroll(List<ScrollSpell> scrolls, SpellType spellType) {
        foreach (ScrollSpell spell in scrolls) {
            if (spell.spellType == spellType) {
                print(spell);
                return spell;
            }
        }

        return null;
    }
}
