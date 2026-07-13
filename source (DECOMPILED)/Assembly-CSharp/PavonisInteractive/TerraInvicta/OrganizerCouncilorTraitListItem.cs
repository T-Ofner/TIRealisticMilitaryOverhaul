using System;
using ModelShark;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000835 RID: 2101
	public class OrganizerCouncilorTraitListItem : MonoBehaviour
	{
		// Token: 0x06004BEF RID: 19439 RVA: 0x002000A0 File Offset: 0x001FE2A0
		public void SetListItem(TITraitTemplate traitTemplate)
		{
			this.traitName.SetText(traitTemplate.displayName);
			this.traitTooltip.SetDelegate("BodyText", () => traitTemplate.fullTraitSummary);
		}

		// Token: 0x04002DCB RID: 11723
		public TMP_Text traitName;

		// Token: 0x04002DCC RID: 11724
		public TooltipTrigger traitTooltip;
	}
}
