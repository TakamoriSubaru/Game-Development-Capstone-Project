using System;
using Oddyseus.Core;
using Oddyseus.Data;
using TMPro;
using UnityEngine;

namespace Oddyseus.UI
{
    // "Choose your next Pack": 3 PackCards.
    public class PackSelectPanel : Panel
    {
        [SerializeField] TMP_Text headerText;
        [Tooltip("Exactly 3 cards")]
        [SerializeField] PackCard[] cards;

        public void Show(Run run, Action<int> onChosen)
        {
            UIUtil.SetText(headerText, "Floor " + run.Floor + ": choose where to sail");
            for (int i = 0; i < cards.Length; i++)
            {
                PackDef p = i < run.PackOffer.Count ? PackCatalog.Get(run.PackOffer[i]) : null;
                int id = p != null ? p.Id : 0;
                cards[i].Bind(p, () => onChosen(id));
            }
            Open();
        }
    }
}
