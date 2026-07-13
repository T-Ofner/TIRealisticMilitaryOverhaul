using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000965 RID: 2405
	public abstract class DamageSource
	{
		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06005B8D RID: 23437 RVA: 0x002B501E File Offset: 0x002B321E
		// (set) Token: 0x06005B8E RID: 23438 RVA: 0x002B5026 File Offset: 0x002B3226
		public CombatWeaponCarrierState attacker { get; protected set; }

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06005B8F RID: 23439 RVA: 0x002B502F File Offset: 0x002B322F
		// (set) Token: 0x06005B90 RID: 23440 RVA: 0x002B5037 File Offset: 0x002B3237
		public Vector3 hitPosition { get; protected set; }

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06005B91 RID: 23441 RVA: 0x002B5040 File Offset: 0x002B3240
		// (set) Token: 0x06005B92 RID: 23442 RVA: 0x002B5048 File Offset: 0x002B3248
		public Damage damage { get; protected set; }

		// Token: 0x06005B93 RID: 23443 RVA: 0x002B5051 File Offset: 0x002B3251
		public DamageSource()
		{
		}
	}
}
