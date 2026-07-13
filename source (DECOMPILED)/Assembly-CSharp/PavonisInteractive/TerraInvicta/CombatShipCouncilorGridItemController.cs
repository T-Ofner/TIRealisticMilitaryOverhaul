using System;
using ModelShark;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008C1 RID: 2241
	public class CombatShipCouncilorGridItemController : MonoBehaviour
	{
		// Token: 0x060055DB RID: 21979 RVA: 0x00273220 File Offset: 0x00271420
		public void SetGridItem(CouncilorView councilor)
		{
			GameControl.assetLoader.LoadAssetForImageAssignment(councilor.mapIconResourcePathCurrent, this.icon);
			if (this.tooltip == null)
			{
				return;
			}
			this.tooltip.SetDelegate("BodyText", () => councilor.councilor.GetDisplayName(GameControl.control.activePlayer));
		}

		// Token: 0x04003CCE RID: 15566
		public Image icon;

		// Token: 0x04003CCF RID: 15567
		public TooltipTrigger tooltip;
	}
}
