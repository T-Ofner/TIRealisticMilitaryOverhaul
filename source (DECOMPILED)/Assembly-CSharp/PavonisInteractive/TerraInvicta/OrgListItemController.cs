using System;
using System.Text;
using ModelShark;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200083C RID: 2108
	public class OrgListItemController : MonoBehaviour
	{
		// Token: 0x06004C80 RID: 19584 RVA: 0x00206E68 File Offset: 0x00205068
		public void UpdateListItem(TIOrgState org)
		{
			StringBuilder stringBuilder = new StringBuilder(org.displayName).Append(org.tierStarsInline);
			if (org.grantsMarked)
			{
				stringBuilder.Append(TIGlobalConfig.globalConfig.warningInlineSpritePath);
			}
			this.orgName.SetText(stringBuilder.ToString());
			this.orgIcon.sprite = org.icon;
			this.orgDescription.SetDelegate("BodyText", () => org.description(true, GameControl.control.activePlayer, false, false));
			this.orgDescription.enabled = true;
		}

		// Token: 0x04002EB7 RID: 11959
		public Image orgIcon;

		// Token: 0x04002EB8 RID: 11960
		public TMP_Text orgName;

		// Token: 0x04002EB9 RID: 11961
		public TooltipTrigger orgDescription;
	}
}
