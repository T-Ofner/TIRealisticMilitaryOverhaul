using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200057C RID: 1404
	public class MonitorController : HumanShipController
	{
		// Token: 0x060024F8 RID: 9464 RVA: 0x000C71C3 File Offset: 0x000C53C3
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			switch (slot)
			{
			case 7:
				return 3;
			case 9:
				return 2;
			case 10:
				if (mount == Mount.TwoHullHoriz)
				{
					return 3;
				}
				return 1;
			case 12:
				if (mount == Mount.TwoHullHoriz)
				{
					return 2;
				}
				return 0;
			}
			return 0;
		}
	}
}
