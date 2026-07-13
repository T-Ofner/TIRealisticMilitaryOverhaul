using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200087E RID: 2174
	public class TinyHabGridItemController : MonoBehaviour
	{
		// Token: 0x0600512A RID: 20778 RVA: 0x0023A3AE File Offset: 0x002385AE
		public void SetGridItem(TIFactionState faction, int value, bool station)
		{
			GameControl.assetLoader.LoadAssetForImageAssignment(station ? faction.template.stationIcon : faction.template.baseIcon, this.habIcon);
			this.valueText.SetText(value.ToString());
		}

		// Token: 0x040035B7 RID: 13751
		public Image habIcon;

		// Token: 0x040035B8 RID: 13752
		public TMP_Text valueText;
	}
}
