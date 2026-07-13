using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000969 RID: 2409
	public interface IWeapon : IComponent
	{
		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06005BA8 RID: 23464
		CombatantController combatant { get; }

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06005BA9 RID: 23465
		Vector3 position { get; }

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06005BAA RID: 23466
		IList<IFireMode> fireModes { get; }

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06005BAB RID: 23467
		// (set) Token: 0x06005BAC RID: 23468
		IFireMode currentFireMode { get; set; }

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06005BAD RID: 23469
		IDamageable target { get; }

		// Token: 0x06005BAE RID: 23470
		bool TryFire(DateTime currentTime);

		// Token: 0x06005BAF RID: 23471
		bool AcquireTarget(DateTime currentTime);
	}
}
