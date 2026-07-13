using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000574 RID: 1396
	public class CruiserController : HumanShipController
	{
		// Token: 0x060024E0 RID: 9440 RVA: 0x000C6C58 File Offset: 0x000C4E58
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			switch (slot)
			{
			case 7:
				if (mount == Mount.TwoNoseVert)
				{
					return 0;
				}
				return 1;
			case 8:
				return 2;
			case 10:
				return 0;
			case 13:
				return 1;
			case 15:
				return 2;
			}
			return 0;
		}
	}
}
