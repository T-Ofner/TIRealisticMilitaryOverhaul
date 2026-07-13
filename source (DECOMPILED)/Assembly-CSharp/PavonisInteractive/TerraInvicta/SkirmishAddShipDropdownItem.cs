using System;
using ModelShark;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007FF RID: 2047
	public class SkirmishAddShipDropdownItem : MonoBehaviour
	{
		// Token: 0x060049FB RID: 18939 RVA: 0x001EF568 File Offset: 0x001ED768
		public void SetTooltipDelegate(string tooltipString)
		{
			this.shipSummaryTip.SetDelegate("BodyText", () => tooltipString);
		}

		// Token: 0x04002AE7 RID: 10983
		public TooltipTrigger shipSummaryTip;
	}
}
