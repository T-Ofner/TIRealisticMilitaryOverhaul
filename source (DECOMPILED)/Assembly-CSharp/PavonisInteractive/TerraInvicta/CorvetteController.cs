using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000573 RID: 1395
	public class CorvetteController : HumanShipController
	{
		// Token: 0x060024DE RID: 9438 RVA: 0x000C6C42 File Offset: 0x000C4E42
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			if (slot != 7)
			{
			}
			return 0;
		}
	}
}
