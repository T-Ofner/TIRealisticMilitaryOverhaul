using System;
using ModelShark;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200084F RID: 2127
	internal class ShipOfficerGridItemController : MonoBehaviour
	{
		// Token: 0x06004DE8 RID: 19944 RVA: 0x002173A4 File Offset: 0x002155A4
		public void UpdateGridItem(TIOfficerState officer)
		{
			GameControl.assetLoader.LoadAssetForImageAssignment(officer.template.GetIconPath(officer.rank), this.icon);
			this.officerTooltip.SetDelegate("BodyText", () => this.OfficerTip(officer));
			if (this.showName)
			{
				this.officerName.SetText(officer.DisplayNameAndJob);
				this.officerName.enabled = true;
				return;
			}
			if (this.officerName != null)
			{
				this.officerName.enabled = false;
			}
		}

		// Token: 0x06004DE9 RID: 19945 RVA: 0x00217451 File Offset: 0x00215651
		private string OfficerTip(TIOfficerState officer)
		{
			return officer.FullDescription;
		}

		// Token: 0x0400316D RID: 12653
		public Image icon;

		// Token: 0x0400316E RID: 12654
		public TooltipTrigger officerTooltip;

		// Token: 0x0400316F RID: 12655
		public TMP_Text officerName;

		// Token: 0x04003170 RID: 12656
		public bool showName;
	}
}
