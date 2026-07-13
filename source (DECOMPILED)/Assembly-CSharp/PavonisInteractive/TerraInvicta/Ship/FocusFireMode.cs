using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000963 RID: 2403
	public class FocusFireMode : TIAttackFireMode, IFireMode
	{
		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06005B7E RID: 23422 RVA: 0x002B4D1E File Offset: 0x002B2F1E
		public virtual string displayName
		{
			get
			{
				return Loc.T("UI.SpaceCombat.Focus");
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06005B7F RID: 23423 RVA: 0x002B4D2A File Offset: 0x002B2F2A
		public virtual string description
		{
			get
			{
				return Loc.T("UI.SpaceCombat.Focus.description");
			}
		}

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06005B80 RID: 23424 RVA: 0x002B4D36 File Offset: 0x002B2F36
		public virtual string iconPath
		{
			get
			{
				return "ui_spacecombat/BUT_mode_focus_fire";
			}
		}

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06005B81 RID: 23425 RVA: 0x002B4D3D File Offset: 0x002B2F3D
		public virtual FireMode mode
		{
			get
			{
				return FireMode.Focus;
			}
		}

		// Token: 0x06005B82 RID: 23426 RVA: 0x002B4D40 File Offset: 0x002B2F40
		public FocusFireMode(IWeapon weapon)
		{
			base.weapon = weapon;
			this.combatant = weapon.combatant;
			this.weaponAsset = weapon as Weapon;
			this.weaponTemplate = this.weaponAsset.weaponTemplate;
			this.weaponClass = this.weaponTemplate.weaponClass;
			if (weapon.combatant.GetCombatantType() == IDamageableType.Ship)
			{
				this.ship = weapon.combatant.ref_shipController;
			}
			this.scaledTargetingRange = SpaceCombatManager.km_to_scale(this.weaponTemplate.targetingRange_km);
		}

		// Token: 0x06005B83 RID: 23427 RVA: 0x002B4DC8 File Offset: 0x002B2FC8
		public IDamageable AcquireTarget(DateTime currentTime, out Vector3 targetPosition, out float distance_km)
		{
			IDamageable damageable = null;
			targetPosition = Vector3.zero;
			CombatantController combatantController = null;
			distance_km = float.MaxValue;
			if (this.ship != null)
			{
				combatantController = this.ship.primaryTarget;
			}
			if (combatantController != null && !combatantController.destructionTriggered)
			{
				bool flag;
				Vector3 positionToTarget = this.weaponAsset.GetPositionToTarget(combatantController, out flag);
				if (!flag && this.weaponAsset.InArc(positionToTarget, combatantController.velocityVector, combatantController.accelerationVector))
				{
					float num = Vector3.Distance(base.weapon.combatant.transform.position, positionToTarget);
					distance_km = SpaceCombatManager.scale_to_km(num);
					if (num <= this.scaledTargetingRange && base.GetExpectedDamage(distance_km, combatantController) >= base.GetMinimumExpectedDamageToFire(combatantController))
					{
						damageable = combatantController;
						targetPosition = positionToTarget;
					}
				}
			}
			return damageable;
		}
	}
}
