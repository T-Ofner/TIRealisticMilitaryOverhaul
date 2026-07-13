using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000575 RID: 1397
	public class DestroyerController : HumanShipController
	{
		// Token: 0x060024E2 RID: 9442 RVA: 0x000C6CB0 File Offset: 0x000C4EB0
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			switch (slot)
			{
			case 7:
				if (mount == Mount.OneNose || mount - Mount.TwoNoseHoriz > 1)
				{
					return 0;
				}
				return 2;
			case 8:
				if (mount == Mount.OneNose || mount - Mount.TwoNoseHoriz > 1)
				{
					return 1;
				}
				return 2;
			case 9:
				return 1;
			case 11:
				return 0;
			}
			return 0;
		}
	}
}
