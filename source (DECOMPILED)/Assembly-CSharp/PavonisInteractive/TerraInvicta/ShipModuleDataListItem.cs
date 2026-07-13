using System;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200084E RID: 2126
	public class ShipModuleDataListItem : MonoBehaviour
	{
		// Token: 0x06004DE6 RID: 19942 RVA: 0x0021736D File Offset: 0x0021556D
		public void Init(FleetsScreenController controller, string name, string value)
		{
			this.controller = controller;
			this.moduleDataName.SetText(name);
			if (!string.IsNullOrEmpty(value))
			{
				this.moduleDataValue.SetText(value);
			}
		}

		// Token: 0x0400316A RID: 12650
		private FleetsScreenController controller;

		// Token: 0x0400316B RID: 12651
		public TMP_Text moduleDataName;

		// Token: 0x0400316C RID: 12652
		public TMP_Text moduleDataValue;
	}
}
