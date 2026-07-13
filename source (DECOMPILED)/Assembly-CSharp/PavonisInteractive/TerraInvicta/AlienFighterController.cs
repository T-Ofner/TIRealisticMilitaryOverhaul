using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200056A RID: 1386
	public class AlienFighterController : AlienShipController
	{
		// Token: 0x060024C5 RID: 9413 RVA: 0x000C6111 File Offset: 0x000C4311
		public override List<GameObject> WhichRadiators(TISpaceShipTemplate ship)
		{
			return new List<GameObject>();
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x000C6118 File Offset: 0x000C4318
		public override int SlotToWeaponMountIndex(int slot, Mount mount)
		{
			return 0;
		}
	}
}
