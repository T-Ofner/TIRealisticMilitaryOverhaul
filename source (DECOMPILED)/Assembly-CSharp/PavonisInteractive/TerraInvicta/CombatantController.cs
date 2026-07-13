using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005AD RID: 1453
	public abstract class CombatantController : MonoBehaviour, IDamageable
	{
		// Token: 0x0600275C RID: 10076
		public abstract SpaceCombatAssetUIController UIController();

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x0600275D RID: 10077 RVA: 0x000D7674 File Offset: 0x000D5874
		public bool isDestroyed
		{
			get
			{
				return this.destructionTriggered;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x0600275E RID: 10078 RVA: 0x000D767C File Offset: 0x000D587C
		public Vector3 position
		{
			get
			{
				return this.GetDamageableTransform.position;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x0600275F RID: 10079 RVA: 0x000D7689 File Offset: 0x000D5889
		public Vector3 localPosition
		{
			get
			{
				return this.GetDamageableTransform.localPosition;
			}
		}

		// Token: 0x06002760 RID: 10080
		public abstract CombatTargetableState GetCombatantState();

		// Token: 0x06002761 RID: 10081
		public abstract IDamageableType GetCombatantType();

		// Token: 0x06002762 RID: 10082
		public abstract Vector3 positionAtTime(DateTime currentTime);

		// Token: 0x06002763 RID: 10083
		public abstract float ApplyDamage(DamageSource source);

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06002764 RID: 10084
		// (set) Token: 0x06002765 RID: 10085
		public abstract List<Collider> hitColliders { get; protected set; }

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06002766 RID: 10086
		// (set) Token: 0x06002767 RID: 10087
		public abstract Vector3 velocityVector { get; protected set; }

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06002768 RID: 10088
		public abstract Vector3 velocityVector_kps { get; }

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06002769 RID: 10089
		public abstract IDamageableType damageableType { get; }

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x0600276A RID: 10090 RVA: 0x000D7696 File Offset: 0x000D5896
		Transform IDamageable.damageableTransform
		{
			get
			{
				return this.GetDamageableTransform;
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x0600276B RID: 10091 RVA: 0x000D769E File Offset: 0x000D589E
		public TISpaceCombatProjectileState ref_projectile
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x0600276D RID: 10093 RVA: 0x000D76AA File Offset: 0x000D58AA
		// (set) Token: 0x0600276C RID: 10092 RVA: 0x000D76A1 File Offset: 0x000D58A1
		public CombatWeaponCarrierState WeaponCarrierState { get; protected set; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x0600276E RID: 10094 RVA: 0x000D76B2 File Offset: 0x000D58B2
		public TIFactionState faction
		{
			get
			{
				CombatWeaponCarrierState weaponCarrierState = this.WeaponCarrierState;
				if (weaponCarrierState == null)
				{
					return null;
				}
				return weaponCarrierState.GetFaction();
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x0600276F RID: 10095 RVA: 0x000D76C5 File Offset: 0x000D58C5
		// (set) Token: 0x06002770 RID: 10096 RVA: 0x000D76CD File Offset: 0x000D58CD
		[HideInInspector]
		public bool destructionTriggered { get; protected set; }

		// Token: 0x06002771 RID: 10097 RVA: 0x000D76D6 File Offset: 0x000D58D6
		public bool IsFriendlyTo(CombatantController combatant)
		{
			return this.alliedCombatants.Contains(combatant);
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06002772 RID: 10098 RVA: 0x000D76E4 File Offset: 0x000D58E4
		// (set) Token: 0x06002773 RID: 10099 RVA: 0x000D76EC File Offset: 0x000D58EC
		public Transform combatantTransform { get; protected set; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06002774 RID: 10100 RVA: 0x000D76F5 File Offset: 0x000D58F5
		// (set) Token: 0x06002775 RID: 10101 RVA: 0x000D76FD File Offset: 0x000D58FD
		public SpaceCombatManager combatMgr { get; protected set; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06002776 RID: 10102 RVA: 0x000D7706 File Offset: 0x000D5906
		public virtual CombatShipController ref_shipController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06002777 RID: 10103 RVA: 0x000D7709 File Offset: 0x000D5909
		public virtual CombatHabModuleController ref_habModuleController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06002778 RID: 10104
		public abstract Vector3 accelerationVector { get; }

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06002779 RID: 10105
		public abstract Vector3 accelerationVector_kps { get; }

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x0600277A RID: 10106
		public abstract CombatTargetableState combatTargetableState { get; }

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x0600277B RID: 10107 RVA: 0x000D770C File Offset: 0x000D590C
		public virtual Transform GetDamageableTransform
		{
			get
			{
				return this.combatantTransform;
			}
		}

		// Token: 0x0600277C RID: 10108
		public abstract float GetCrossSectionalArea_m2(float angle);

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x0600277D RID: 10109 RVA: 0x000D7714 File Offset: 0x000D5914
		// (set) Token: 0x0600277E RID: 10110 RVA: 0x000D771C File Offset: 0x000D591C
		public bool isMissileSaturated { get; protected set; }

		// Token: 0x06002780 RID: 10112 RVA: 0x000D7738 File Offset: 0x000D5938
		Transform IDamageable.get_transform()
		{
			return base.transform;
		}

		// Token: 0x04001CFC RID: 7420
		[HideInInspector]
		public List<CombatantController> alliedCombatants;

		// Token: 0x04001CFD RID: 7421
		[HideInInspector]
		public List<CombatantController> enemyCombatants;

		// Token: 0x04001D01 RID: 7425
		public List<IDamageable> ECMDefeats = new List<IDamageable>();
	}
}
