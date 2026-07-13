using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000801 RID: 2049
	public class SkirmishFactionToggleItem : MonoBehaviour
	{
		// Token: 0x060049FF RID: 18943 RVA: 0x001EF5C3 File Offset: 0x001ED7C3
		private void OnEnable()
		{
			base.StartCoroutine(this.ValidateToggle());
		}

		// Token: 0x06004A00 RID: 18944 RVA: 0x001EF5D2 File Offset: 0x001ED7D2
		private IEnumerator ValidateToggle()
		{
			yield return null;
			if ((this.factionIndex == 0 && this.textLabel.text == this.controller.skirmishFactionDropdown[1].options[this.controller.skirmishFactionDropdown[1].value].text) || (this.factionIndex == 1 && this.textLabel.text == this.controller.skirmishFactionDropdown[0].options[this.controller.skirmishFactionDropdown[0].value].text))
			{
				this.toggleItem.interactable = false;
				this.textLabel.color = TIUtilities.UIDisabled;
			}
			else
			{
				this.toggleItem.interactable = true;
				this.textLabel.color = TIUtilities.UITextColor;
			}
			yield break;
		}

		// Token: 0x04002AE9 RID: 10985
		public Toggle toggleItem;

		// Token: 0x04002AEA RID: 10986
		public TMP_Text textLabel;

		// Token: 0x04002AEB RID: 10987
		public StartMenuController controller;

		// Token: 0x04002AEC RID: 10988
		public int factionIndex;
	}
}
