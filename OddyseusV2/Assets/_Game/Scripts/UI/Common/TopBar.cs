using Oddyseus.Core;
using TMPro;
using UnityEngine;

namespace Oddyseus.UI
{
    // Shows Floor, Pack, Men, Food, Gold and Blessings. Every field is optional.
    public class TopBar : MonoBehaviour
    {
        [SerializeField] TMP_Text floorText;
        [SerializeField] TMP_Text packText;
        [SerializeField] TMP_Text menText;
        [SerializeField] TMP_Text foodText;
        [SerializeField] TMP_Text goldText;
        [SerializeField] TMP_Text blessingText;

        public void Refresh(Run run)
        {
            if (run == null) return;
            UIUtil.SetText(floorText, "Floor " + run.Floor + "/" + Oddyseus.Data.Balance.Floors);
            var pack = run.CurrentPack;
            UIUtil.SetText(packText, pack != null ? pack.Name : "Choose a Pack");
            UIUtil.SetText(menText, "Men " + run.Men);
            UIUtil.SetText(foodText, "Food " + run.Food + "/" + Oddyseus.Data.Balance.FoodCap);
            UIUtil.SetText(goldText, "Gold " + run.Gold);
            UIUtil.SetText(blessingText, "Blessings " + run.Blessings.Count + "/" + Oddyseus.Data.Balance.MaxBlessings);
        }
    }
}
