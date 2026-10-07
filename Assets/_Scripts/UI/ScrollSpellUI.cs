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
                spell.spellType = spellType;
                scroll.transform.SetParent(layoutGroup.transform, false);
                scrolls.Add(spell);
                //add logic to change sprite based on spell type
                break;
            case ScrollUI.Remove:
                ScrollSpell removedScroll = scrolls.Find(scroll => scroll.spellType == spellType);
                scrolls.Remove(removedScroll);
                Destroy(removedScroll.gameObject);
                break;
        }
    }
}
