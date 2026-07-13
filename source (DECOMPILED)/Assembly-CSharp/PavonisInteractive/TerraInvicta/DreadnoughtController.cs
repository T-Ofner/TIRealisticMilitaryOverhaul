using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000576 RID: 1398
	public class DreadnoughtController : HumanShipController
	{
		// Token: 0x060024E4 RID: 9444 RVA: 0x000C6D08 File Offset: 0x000C4F08
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			switch (slot)
			{
			case 7:
				return 0;
			case 8:
				if (mount == Mount.ThreeNoseAngle)
				{
					return 0;
				}
				return 2;
			case 9:
				if (mount == Mount.ThreeNoseAngle)
				{
					return 0;
				}
				return 1;
			case 16:
				return 6;
			case 17:
				return 7;
			case 18:
				return 0;
			case 19:
				return 1;
			case 20:
				return 2;
			case 21:
				return 3;
			case 22:
				return 4;
			case 23:
				return 5;
			}
			return 0;
		}
	}
}
