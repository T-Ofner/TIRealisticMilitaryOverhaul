using System;
using ModelShark;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000870 RID: 2160
	public class IntelAtrocitiesGridItemController : MonoBehaviour
	{
		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x0600509B RID: 20635 RVA: 0x00232ADD File Offset: 0x00230CDD
		// (set) Token: 0x0600509C RID: 20636 RVA: 0x00232AE5 File Offset: 0x00230CE5
		public TIFactionState faction { get; private set; }

		// Token: 0x0600509D RID: 20637 RVA: 0x00232AEE File Offset: 0x00230CEE
		public void InitListItem(TIFactionState faction)
		{
			this.factionIcon.sprite = faction.factionIcon64UI;
			this.faction = faction;
			this.SetListItem(false);
		}

		// Token: 0x0600509E RID: 20638 RVA: 0x00232B10 File Offset: 0x00230D10
		public void SetListItem(bool fillerItem = false)
		{
			this.numAtrocities.SetText(this.faction.atrocities.ToString("N0"));
			this.tip.enabled = !fillerItem;
			this.tip.SetDelegate("BodyText", () => this.faction.AtrocityCauseTable());
			this.factionIcon.gameObject.SetActive(!fillerItem);
			this.numAtrocities.gameObject.SetActive(!fillerItem);
			this.backgroundImage.sprite = (fillerItem ? this.fillerBackground : this.defaultBackground);
			this.fillerLines.SetActive(fillerItem);
		}

		// Token: 0x0400345B RID: 13403
		public Image factionIcon;

		// Token: 0x0400345C RID: 13404
		public TMP_Text numAtrocities;

		// Token: 0x0400345E RID: 13406
		public GameObject fillerLines;

		// Token: 0x0400345F RID: 13407
		public Image backgroundImage;

		// Token: 0x04003460 RID: 13408
		public Sprite defaultBackground;

		// Token: 0x04003461 RID: 13409
		public Sprite fillerBackground;

		// Token: 0x04003462 RID: 13410
		public TooltipTrigger tip;
	}
}
