using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000964 RID: 2404
	public class GuardianFireMode : IFireMode
	{
		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06005B84 RID: 23428 RVA: 0x002B4E8E File Offset: 0x002B308E
		// (set) Token: 0x06005B85 RID: 23429 RVA: 0x002B4E96 File Offset: 0x002B3096
		public IWeapon weapon { get; private set; }

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06005B86 RID: 23430 RVA: 0x002B4E9F File Offset: 0x002B309F
		public FireMode mode
		{
			get
			{
				return FireMode.Guardian;
			}
		}

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06005B87 RID: 23431 RVA: 0x002B4EA2 File Offset: 0x002B30A2
		public string displayName
		{
			get
			{
				if (!this.weaponTemplate.CanOnlyDefensivelyTargetMissiles())
				{
					return Loc.T("UI.SpaceCombat.Guardian");
				}
				return Loc.T("UI.SpaceCombat.MissileGuardian");
			}
		}

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06005B88 RID: 23432 RVA: 0x002B4EC6 File Offset: 0x002B30C6
		public string description
		{
			get
			{
				if (!this.weaponTemplate.CanOnlyDefensivelyTargetMissiles())
				{
					return Loc.T("UI.SpaceCombat.Guardian.description");
				}
				return Loc.T("UI.SpaceCombat.MissileGuardian.description");
			}
		}

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06005B89 RID: 23433 RVA: 0x002B4EEA File Offset: 0x002B30EA
		public string iconPath
		{
			get
			{
				if (!this.weaponTemplate.CanOnlyDefensivelyTargetMissiles())
				{
					return "ui_spacecombat/BUT_mode_guardian";
				}
				return "ui_spacecombat/BUT_mode_missileguardian";
			}
		}

		// Token: 0x06005B8A RID: 23434 RVA: 0x002B4F04 File Offset: 0x002B3104
		public GuardianFireMode(IWeapon weapon, bool isAI)
		{
			this.weapon = weapon;
			this.weaponAsset = weapon as Weapon;
			this.weaponTemplate = this.weaponAsset.weaponTemplate;
			this.offense = new OffenseFireMode(weapon);
			this.defense = new DefenseFireMode(weapon);
			this.SetAIManagement(isAI);
		}

		// Token: 0x06005B8B RID: 23435 RVA: 0x002B4F5A File Offset: 0x002B315A
		public void SetAIManagement(bool setting)
		{
			this.IsAI = setting;
		}

		// Token: 0x06005B8C RID: 23436 RVA: 0x002B4F64 File Offset: 0x002B3164
		public IDamageable AcquireTarget(DateTime currentTime, out Vector3 targetPosition, out float distanceToTarget_km)
		{
			this.cachedTarget = null;
			IDamageable damageable = this.defense.AcquireTarget(currentTime, out targetPosition, out distanceToTarget_km);
			if (this.IsAI && damageable != null && this.weaponTemplate.noseWeapon && distanceToTarget_km > 300f && damageable.damageableType == IDamageableType.BallisticProjectile && damageable.ref_projectile.originWeapon.warheadMass_kg < 100f)
			{
				this.cachedTarget = damageable;
				this.cachedDistanceToTarget_km = distanceToTarget_km;
				this.cachedTargetPosition = targetPosition;
				damageable = null;
			}
			if (damageable == null)
			{
				damageable = this.offense.AcquireTarget(currentTime, out targetPosition, out distanceToTarget_km);
			}
			if (this.IsAI && damageable == null)
			{
				damageable = this.cachedTarget;
				distanceToTarget_km = this.cachedDistanceToTarget_km;
				targetPosition = this.cachedTargetPosition;
			}
			return damageable;
		}

		// Token: 0x0400412A RID: 16682
		private readonly Weapon weaponAsset;

		// Token: 0x0400412B RID: 16683
		private readonly TIShipWeaponTemplate weaponTemplate;

		// Token: 0x0400412C RID: 16684
		private bool IsAI;

		// Token: 0x0400412D RID: 16685
		private IDamageable cachedTarget;

		// Token: 0x0400412E RID: 16686
		private float cachedDistanceToTarget_km;

		// Token: 0x0400412F RID: 16687
		private Vector3 cachedTargetPosition;

		// Token: 0x04004130 RID: 16688
		private readonly OffenseFireMode offense;

		// Token: 0x04004131 RID: 16689
		private readonly DefenseFireMode defense;
	}
}
