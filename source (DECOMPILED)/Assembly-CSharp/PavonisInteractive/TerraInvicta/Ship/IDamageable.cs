using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000967 RID: 2407
	public interface IDamageable
	{
		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06005B97 RID: 23447
		Vector3 position { get; }

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06005B98 RID: 23448
		bool isDestroyed { get; }

		// Token: 0x06005B99 RID: 23449
		Vector3 positionAtTime(DateTime timeToProject);

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06005B9A RID: 23450
		List<Collider> hitColliders { get; }

		// Token: 0x06005B9B RID: 23451
		float ApplyDamage(DamageSource source);

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06005B9C RID: 23452
		CombatTargetableState combatTargetableState { get; }

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06005B9D RID: 23453
		TISpaceCombatProjectileState ref_projectile { get; }

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06005B9E RID: 23454
		Vector3 accelerationVector { get; }

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06005B9F RID: 23455
		Vector3 accelerationVector_kps { get; }

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06005BA0 RID: 23456
		Vector3 velocityVector { get; }

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06005BA1 RID: 23457
		Vector3 velocityVector_kps { get; }

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06005BA2 RID: 23458
		IDamageableType damageableType { get; }

		// Token: 0x06005BA3 RID: 23459
		float GetCrossSectionalArea_m2(float angle = 3.4028235E+38f);

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06005BA4 RID: 23460
		Transform damageableTransform { get; }

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06005BA5 RID: 23461
		Transform transform { get; }
	}
}
