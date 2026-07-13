using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000577 RID: 1399
	public class EscortController : HumanShipController
	{
		// Token: 0x060024E6 RID: 9446 RVA: 0x000C6D90 File Offset: 0x000C4F90
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			if (slot == 7)
			{
				return 0;
			}
			if (slot != 8)
			{
				return 0;
			}
			return 1;
		}
	}
}
