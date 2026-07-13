using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200056C RID: 1388
	public class AlienGunshipController : AlienShipController
	{
		// Token: 0x060024CB RID: 9419 RVA: 0x000C61E4 File Offset: 0x000C43E4
		public override List<GameObject> WhichRadiators(TISpaceShipTemplate ship)
		{
			List<GameObject> list = new List<GameObject>();
			float num = 0f;
			if (ship.powerPlantTemplate != null && ship.driveTemplate != null)
			{
				num = ship.radiatorTemplate.radiatorArea_m2(ship.wasteHeat_GW);
			}
			if (num < 800f)
			{
				list.Add(this.radiator1030);
				list.Add(this.radiator130);
			}
			else
			{
				list.Add(this.radiator1030);
				list.Add(this.radiator130);
				list.Add(this.radiator6);
			}
			return list;
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x000C6266 File Offset: 0x000C4466
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			return 0;
		}
	}
}
