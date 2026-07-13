using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000572 RID: 1394
	public class BattleshipController : HumanShipController
	{
		// Token: 0x060024DC RID: 9436 RVA: 0x000C6BD8 File Offset: 0x000C4DD8
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			switch (slot)
			{
			case 7:
				if (mount == Mount.TwoNoseVert)
				{
					return 0;
				}
				return 2;
			case 8:
				if (mount == Mount.TwoNoseVert)
				{
					return 0;
				}
				return 1;
			case 9:
				return 0;
			case 10:
				return 1;
			case 12:
				return 2;
			case 13:
				return 3;
			case 16:
				return 4;
			case 17:
				return 5;
			}
			return 0;
		}
	}
}
