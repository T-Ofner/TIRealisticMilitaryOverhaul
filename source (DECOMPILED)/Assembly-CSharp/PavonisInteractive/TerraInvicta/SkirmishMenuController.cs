using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000802 RID: 2050
	public class SkirmishMenuController : MenuController
	{
		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06004A02 RID: 18946 RVA: 0x001EF5E9 File Offset: 0x001ED7E9
		public IEnumerable<SkirmishShipListItemController> skirmishShipElements
		{
			get
			{
				return base.GetComponentsInChildren<SkirmishShipListItemController>();
			}
		}
	}
}
