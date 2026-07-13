using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008A0 RID: 2208
	public class PolicyListItemController : MonoBehaviour
	{
		// Token: 0x06005396 RID: 21398 RVA: 0x0025C008 File Offset: 0x0025A208
		public void SetListItem(NotificationScreenController controller, TIPolicyOption policyOption, TINationState nationState)
		{
			this.controller = controller;
			this.policyOption = policyOption;
			this.policyName.SetText(policyOption.GetDisplayName());
			string text = policyOption.GetDescription();
			if (policyOption.GetPolicyType() == PolicyType.TransferRegionsOption && policyOption.GetPossibleTargets(nationState).Contains(GameStateManager.AlienNation()))
			{
				text = new StringBuilder(text).Append(Loc.T("TransferRegionsOption.specialDescription")).ToString();
			}
			this.policyDescription.SetText(text);
			this.policySelectionButton.interactable = policyOption.Allowed(nationState);
		}

		// Token: 0x06005397 RID: 21399 RVA: 0x0025C091 File Offset: 0x0025A291
		public void OnClicked()
		{
			this.controller.confirmPanelObject.SetActive(false);
			this.controller.PolicySelected(this.policyOption);
		}

		// Token: 0x040039C1 RID: 14785
		private NotificationScreenController controller;

		// Token: 0x040039C2 RID: 14786
		public TMP_Text policyName;

		// Token: 0x040039C3 RID: 14787
		public TMP_Text policyDescription;

		// Token: 0x040039C4 RID: 14788
		public Button policySelectionButton;

		// Token: 0x040039C5 RID: 14789
		private TIPolicyOption policyOption;
	}
}
