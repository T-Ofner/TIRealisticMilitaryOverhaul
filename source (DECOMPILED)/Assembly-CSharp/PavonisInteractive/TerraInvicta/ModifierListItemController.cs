using System;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200083B RID: 2107
	public class ModifierListItemController : MonoBehaviour
	{
		// Token: 0x06004C7D RID: 19581 RVA: 0x00206E00 File Offset: 0x00205000
		public void Init(CouncilorMissionCanvasController controller)
		{
			this.controller = controller;
		}

		// Token: 0x06004C7E RID: 19582 RVA: 0x00206E0C File Offset: 0x0020500C
		public void SetModifiers(string modifierName, float modifierValue)
		{
			this.modifierName.text = modifierName;
			if (Mathf.Round(modifierValue) == modifierValue)
			{
				this.modifierValue.text = modifierValue.ToString("N0");
				return;
			}
			this.modifierValue.text = modifierValue.ToString("N1");
		}

		// Token: 0x04002EB4 RID: 11956
		public CouncilorMissionCanvasController controller;

		// Token: 0x04002EB5 RID: 11957
		public TMP_Text modifierName;

		// Token: 0x04002EB6 RID: 11958
		public TMP_Text modifierValue;
	}
}
