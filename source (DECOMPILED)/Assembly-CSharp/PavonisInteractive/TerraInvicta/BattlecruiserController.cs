using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000571 RID: 1393
	public class BattlecruiserController : HumanShipController
	{
		// Token: 0x060024DA RID: 9434 RVA: 0x000C6B24 File Offset: 0x000C4D24
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			switch (slot)
			{
			case 7:
				switch (mount)
				{
				case Mount.OneNose:
					return 1;
				}
				return 0;
			case 8:
				switch (mount)
				{
				case Mount.TwoHullVert:
				case Mount.TwoNoseHoriz:
				case Mount.ThreeNoseAngle:
					return 0;
				default:
					return 3;
				}
				break;
			case 9:
				switch (mount)
				{
				case Mount.TwoHullVert:
				case Mount.TwoNoseHoriz:
				case Mount.ThreeNoseAngle:
					return 0;
				default:
					return 2;
				}
				break;
			case 11:
				return 0;
			case 14:
				return 1;
			}
			return 0;
		}
	}
}
