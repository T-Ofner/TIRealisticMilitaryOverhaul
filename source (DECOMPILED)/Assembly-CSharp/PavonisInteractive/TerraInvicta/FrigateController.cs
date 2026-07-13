using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000579 RID: 1401
	public class FrigateController : HumanShipController
	{
		// Token: 0x060024F2 RID: 9458 RVA: 0x000C70BC File Offset: 0x000C52BC
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			switch (slot)
			{
			case 7:
				return 0;
			case 8:
				return 0;
			case 11:
				return 1;
			}
			return 0;
		}
	}
}
