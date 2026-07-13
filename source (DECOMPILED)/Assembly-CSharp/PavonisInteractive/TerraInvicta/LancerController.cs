using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200057B RID: 1403
	public class LancerController : HumanShipController
	{
		// Token: 0x060024F6 RID: 9462 RVA: 0x000C70FC File Offset: 0x000C52FC
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			switch (slot)
			{
			case 7:
				if (mount - Mount.ThreeNoseAngle <= 1)
				{
					return 0;
				}
				return 4;
			case 8:
				switch (mount)
				{
				case Mount.TwoNoseHoriz:
				case Mount.ThreeNoseAngle:
				case Mount.FourNose:
					return 0;
				}
				return 2;
			case 9:
				switch (mount)
				{
				case Mount.TwoNoseHoriz:
				case Mount.ThreeNoseAngle:
				case Mount.FourNose:
					return 0;
				}
				return 3;
			case 10:
				switch (mount)
				{
				case Mount.TwoNoseHoriz:
				case Mount.ThreeNoseAngle:
				case Mount.FourNose:
					return 0;
				}
				return 1;
			case 11:
				return 0;
			case 14:
				return 1;
			case 18:
				return 2;
			}
			return 0;
		}
	}
}
