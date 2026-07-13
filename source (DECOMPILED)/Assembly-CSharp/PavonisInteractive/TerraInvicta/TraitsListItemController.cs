using System;
using ModelShark;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000838 RID: 2104
	public class TraitsListItemController : MonoBehaviour
	{
		// Token: 0x06004BF8 RID: 19448 RVA: 0x00200200 File Offset: 0x001FE400
		public void UpdateListItem(TITraitTemplate traitTemplate, int k, bool isLast = false)
		{
			this.traitName.SetText(traitTemplate.displayName);
			this.traitSummary.SetDelegate("BodyText", () => traitTemplate.fullTraitSummary);
			if (this.dividingLine != null)
			{
				this.dividingLine.enabled = !isLast;
			}
		}

		// Token: 0x04002DD6 RID: 11734
		public TMP_Text traitName;

		// Token: 0x04002DD7 RID: 11735
		public TooltipTrigger traitSummary;

		// Token: 0x04002DD8 RID: 11736
		public Image dividingLine;
	}
}
