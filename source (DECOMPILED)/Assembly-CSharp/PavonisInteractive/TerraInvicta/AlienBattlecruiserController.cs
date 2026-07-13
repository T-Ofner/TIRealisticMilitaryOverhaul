using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000563 RID: 1379
	public class AlienBattlecruiserController : AlienShipController
	{
		// Token: 0x060024B0 RID: 9392 RVA: 0x000C5A20 File Offset: 0x000C3C20
		public override List<GameObject> WhichRadiators(TISpaceShipTemplate ship)
		{
			return new List<GameObject> { this.radiator1030, this.radiator130, this.radiator430, this.radiator730 };
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x000C5A58 File Offset: 0x000C3C58
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			switch (slot)
			{
			case 7:
				return 0;
			case 8:
				if (mount == Mount.TwoNoseHoriz || mount == Mount.ThreeNoseAngle)
				{
					return 0;
				}
				return 2;
			case 9:
				if (mount == Mount.TwoNoseHoriz || mount == Mount.ThreeNoseAngle)
				{
					return 0;
				}
				return 1;
			case 10:
				return 0;
			case 13:
				return 1;
			case 16:
				return 2;
			}
			Log.Warn("Couldn't find slot-to-mount data in AlienBattlecruiserController", Array.Empty<object>());
			return 0;
		}
	}
}
