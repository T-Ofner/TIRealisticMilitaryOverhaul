using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007B0 RID: 1968
	[Serializable]
	public class TISpaceCombatWaypointState : TIGameState
	{
		// Token: 0x060042E1 RID: 17121 RVA: 0x001B0DA8 File Offset: 0x001AEFA8
		public override void PostGameStateCreateInit_OnCreationOnly_1()
		{
			base.PostGameStateCreateInit_OnCreationOnly_1();
		}

		// Token: 0x040027BC RID: 10172
		[SerializeField]
		public Vector3 position;

		// Token: 0x040027BD RID: 10173
		[SerializeField]
		public Vector3 velocityVector;

		// Token: 0x040027BE RID: 10174
		[SerializeField]
		public TISpaceShipState ship;

		// Token: 0x040027BF RID: 10175
		[SerializeField]
		public string name;

		// Token: 0x040027C0 RID: 10176
		[SerializeField]
		public TIDateTime eta;

		// Token: 0x040027C1 RID: 10177
		[SerializeField]
		public bool locked;

		// Token: 0x040027C2 RID: 10178
		[SerializeField]
		public bool enabled;
	}
}
