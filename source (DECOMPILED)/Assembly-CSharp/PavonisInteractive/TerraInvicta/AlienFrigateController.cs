using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200056B RID: 1387
	public class AlienFrigateController : AlienShipController
	{
		// Token: 0x060024C8 RID: 9416 RVA: 0x000C6124 File Offset: 0x000C4324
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
				list.Add(this.radiator430);
				list.Add(this.radiator730);
			}
			return list;
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x000C61B2 File Offset: 0x000C43B2
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			if (slot <= 9)
			{
				if (slot == 7)
				{
					return 0;
				}
				if (slot == 9)
				{
					return 0;
				}
			}
			else
			{
				if (slot == 12)
				{
					return 1;
				}
				if (slot == 14)
				{
					return 2;
				}
			}
			return 0;
		}
	}
}
