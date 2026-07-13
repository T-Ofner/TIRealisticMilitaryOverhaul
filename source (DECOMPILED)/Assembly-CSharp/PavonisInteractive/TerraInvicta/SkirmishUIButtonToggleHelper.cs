using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000805 RID: 2053
	public class SkirmishUIButtonToggleHelper : MonoBehaviour
	{
		// Token: 0x06004A19 RID: 18969 RVA: 0x001EFF48 File Offset: 0x001EE148
		public void Toggle()
		{
			if (this.targetToggle != null)
			{
				this.dropdown.SetValueWithoutNotify(base.transform.parent.GetSiblingIndex() - 1);
				this.dropdown.RefreshShownValue();
				this.listItemController.OnShipDropdownChanged();
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_MyFleetSelect", false, false);
			}
		}

		// Token: 0x04002B00 RID: 11008
		[SerializeField]
		private Toggle targetToggle;

		// Token: 0x04002B01 RID: 11009
		[SerializeField]
		private TMP_Dropdown dropdown;

		// Token: 0x04002B02 RID: 11010
		[SerializeField]
		private SkirmishShipListItemController listItemController;
	}
}
