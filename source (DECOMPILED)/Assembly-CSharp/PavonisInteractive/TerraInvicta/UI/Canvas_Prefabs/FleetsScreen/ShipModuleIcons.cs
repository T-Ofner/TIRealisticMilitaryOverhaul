using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.UI.Canvas_Prefabs.FleetsScreen
{
	// Token: 0x0200091E RID: 2334
	public class ShipModuleIcons : MonoBehaviour
	{
		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06005904 RID: 22788 RVA: 0x0028C450 File Offset: 0x0028A650
		public IEnumerable<ShipModuleListItem> icons
		{
			get
			{
				return this.iconsContainer.GetComponentsInChildren<ShipModuleListItem>();
			}
		}

		// Token: 0x04004011 RID: 16401
		public Canvas canvas;

		// Token: 0x04004012 RID: 16402
		public Transform iconsContainer;
	}
}
