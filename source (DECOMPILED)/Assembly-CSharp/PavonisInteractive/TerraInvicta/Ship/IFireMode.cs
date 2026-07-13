using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000971 RID: 2417
	public interface IFireMode
	{
		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06005BDA RID: 23514
		IWeapon weapon { get; }

		// Token: 0x06005BDB RID: 23515
		IDamageable AcquireTarget(DateTime currentTime, out Vector3 positionToTarget, out float distanceToTarget_km);

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06005BDC RID: 23516
		FireMode mode { get; }

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06005BDD RID: 23517
		string displayName { get; }

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x06005BDE RID: 23518
		string description { get; }

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x06005BDF RID: 23519
		string iconPath { get; }
	}
}
