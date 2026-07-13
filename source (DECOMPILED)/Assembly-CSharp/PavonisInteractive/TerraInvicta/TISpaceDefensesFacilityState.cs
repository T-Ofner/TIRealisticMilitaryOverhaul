using System;
using System.Collections.Generic;
using System.Linq;
using FullSerializer;
using PavonisInteractive.TerraInvicta.Ship;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200076D RID: 1901
	public class TISpaceDefensesFacilityState : TIRegionSpaceFacilityState, CombatWeaponCarrierState
	{
		// Token: 0x060039C4 RID: 14788 RVA: 0x00154214 File Offset: 0x00152414
		public override float GetAIValuation()
		{
			return (float)(this.Extant() ? 1 : 0);
		}

		// Token: 0x060039C5 RID: 14789 RVA: 0x00154223 File Offset: 0x00152423
		public override string GetDisplayName(TIFactionState faction)
		{
			return Loc.T("TIRegionTemplate.SpaceDefenseName.Generic", new object[] { base.region.displayName });
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x060039C6 RID: 14790 RVA: 0x00154243 File Offset: 0x00152443
		public override string descriptor
		{
			get
			{
				return Loc.T("UI.Nation.SpaceDefenseFacility");
			}
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x060039C7 RID: 14791 RVA: 0x0015424F File Offset: 0x0015244F
		public override string description
		{
			get
			{
				return Loc.T("UI.Nation.SpaceDefenseDescription");
			}
		}

		// Token: 0x060039C8 RID: 14792 RVA: 0x0015425B File Offset: 0x0015245B
		public override bool Extant()
		{
			return base.region.antiSpaceDefenses;
		}

		// Token: 0x060039C9 RID: 14793 RVA: 0x00154268 File Offset: 0x00152468
		public override int GetSize()
		{
			return 1;
		}

		// Token: 0x060039CA RID: 14794 RVA: 0x0015426B File Offset: 0x0015246B
		public override Sprite GetIcon(TIFactionState faction)
		{
			return AssetCacheManager.spaceDefensesIcon;
		}

		// Token: 0x060039CB RID: 14795 RVA: 0x00154272 File Offset: 0x00152472
		public override string GetIconResourcePath(TIFactionState faction)
		{
			return TemplateManager.global.pathGeoscapeSpaceDefenses;
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x0015427E File Offset: 0x0015247E
		public override string GetIllustrationPath(TIFactionState faction)
		{
			return TemplateManager.global.illus_spaceDefensesPath;
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x0015428C File Offset: 0x0015248C
		public void SetLaserDefenseWeaponTemplate()
		{
			this.weaponTemplate = TILaserWeaponTemplate.GetBestHeavyDefenseLaser(base.region.nation.executiveFaction, this.ref_spaceBody, 0);
			if (this.weaponTemplate != null)
			{
				this.weaponTemplateName = this.weaponTemplate.dataName;
				return;
			}
			this.weaponTemplateName = "RegionDefenseIRLaser";
			this.weaponTemplate = TemplateManager.Find<TILaserWeaponTemplate>(this.weaponTemplateName, false);
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x001542F2 File Offset: 0x001524F2
		public TIGameState GetTargetableState()
		{
			return this;
		}

		// Token: 0x060039CF RID: 14799 RVA: 0x001542F5 File Offset: 0x001524F5
		public TIFactionState GetFaction()
		{
			return this.ref_faction;
		}

		// Token: 0x060039D0 RID: 14800 RVA: 0x001542FD File Offset: 0x001524FD
		public bool WeaponIsOperable(ModuleDataEntry weaponData)
		{
			return true;
		}

		// Token: 0x060039D1 RID: 14801 RVA: 0x00154300 File Offset: 0x00152500
		public bool WeaponCanFire(ModuleDataEntry weaponData)
		{
			return this.WeaponIsOperable(weaponData);
		}

		// Token: 0x060039D2 RID: 14802 RVA: 0x00154309 File Offset: 0x00152509
		public void FireWeapon(ModuleDataEntry module, TISpaceCombatProjectileState targetedProjectile = null)
		{
		}

		// Token: 0x060039D3 RID: 14803 RVA: 0x0015430B File Offset: 0x0015250B
		public void AddTargetedProjectile(TISpaceCombatProjectileState projectile)
		{
		}

		// Token: 0x060039D4 RID: 14804 RVA: 0x0015430D File Offset: 0x0015250D
		public float FireControlFunction()
		{
			return 1f;
		}

		// Token: 0x060039D5 RID: 14805 RVA: 0x00154314 File Offset: 0x00152514
		public TISpaceShipState ref_shipCarrier()
		{
			return null;
		}

		// Token: 0x060039D6 RID: 14806 RVA: 0x00154317 File Offset: 0x00152517
		public TIHabModuleState ref_habModuleCarrier()
		{
			return null;
		}

		// Token: 0x060039D7 RID: 14807 RVA: 0x0015431A File Offset: 0x0015251A
		public bool isShip()
		{
			return false;
		}

		// Token: 0x060039D8 RID: 14808 RVA: 0x0015431D File Offset: 0x0015251D
		public bool isHabModule()
		{
			return false;
		}

		// Token: 0x060039D9 RID: 14809 RVA: 0x00154320 File Offset: 0x00152520
		public float TargetingBonus(TIShipWeaponTemplate weapon, TIHabState alliedHab)
		{
			return TIEffectsState.SumEffectsModifiers(Context.TargetingComputerBonus, base.region.nation.executiveFaction, 0f, null);
		}

		// Token: 0x060039DA RID: 14810 RVA: 0x00154344 File Offset: 0x00152544
		public override void PostInitializationInit_4()
		{
			base.PostInitializationInit_4();
			if (this.Extant())
			{
				if (!base.region.underBombardment || string.IsNullOrEmpty(this.weaponTemplateName))
				{
					this.SetLaserDefenseWeaponTemplate();
					return;
				}
				this.weaponTemplate = TemplateManager.Find<TILaserWeaponTemplate>(this.weaponTemplateName, false);
				if (this.weaponTemplate == null)
				{
					this.SetLaserDefenseWeaponTemplate();
				}
			}
		}

		// Token: 0x060039DB RID: 14811 RVA: 0x001543A0 File Offset: 0x001525A0
		public static bool STOShouldShootBack(TIRegionState shooter, TIGameState bombardmentTarget)
		{
			if (bombardmentTarget.ref_region.spaceDefenseFacility.Extant())
			{
				bool flag = false;
				if (bombardmentTarget.isArmyState && bombardmentTarget.ref_army.homeNation.IsAlliedWith(shooter.nation, true))
				{
					flag = true;
				}
				else if (bombardmentTarget.isRegionState || bombardmentTarget.isRegionSpaceFacility)
				{
					flag = true;
				}
				else if (bombardmentTarget.isRegionAlienFacility || bombardmentTarget.isRegionLandedUFO)
				{
					TIFactionState executiveFaction = shooter.nation.executiveFaction;
					flag = executiveFaction != null && executiveFaction.permanentAlly(bombardmentTarget.ref_faction);
				}
				else if (bombardmentTarget.isRegionXenoformingState)
				{
					flag = shooter.nation.alienNation;
				}
				return flag;
			}
			return false;
		}

		// Token: 0x060039DC RID: 14812 RVA: 0x00154444 File Offset: 0x00152644
		public static TISpaceShipState SelectEarthSTOTarget(TIRegionState shooter, TIDateTime time, TISpaceFleetState targetFleet = null, bool lineOfSightEstablished = false)
		{
			List<TISpaceShipState> list = new List<TISpaceShipState>();
			if (targetFleet == null || !lineOfSightEstablished)
			{
				using (List<TISpaceFleetState>.Enumerator enumerator = shooter.ref_spaceBody.fleetsInOrbit.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TISpaceFleetState tispaceFleetState = enumerator.Current;
						TIGameState bombardmentTarget = tispaceFleetState.bombardmentTarget;
						if (bombardmentTarget != null && bombardmentTarget.ref_region == shooter.ref_region && TISpaceDefensesFacilityState.STOShouldShootBack(shooter, bombardmentTarget) && (lineOfSightEstablished || TISpaceShipState.BombardmentTargetInLineOfSight(tispaceFleetState.ships[0], shooter, time)))
						{
							list.AddRange(tispaceFleetState.ships);
						}
					}
					goto IL_00CA;
				}
			}
			list.AddRange(targetFleet.ships);
			IL_00CA:
			Dictionary<TISpaceShipState, float> targetDict = list.ToDictionary<TISpaceShipState, TISpaceShipState, float>((TISpaceShipState x) => x, (TISpaceShipState x) => x.BombardmentValue(shooter.ref_spaceBody));
			if (list.Count > 0)
			{
				if (targetDict.Values.Any<float>((float x) => x > 0f))
				{
					return list.SelectRandomWeightedItem<TISpaceShipState>((TISpaceShipState x) => targetDict[x], -1f, 1E-37f);
				}
			}
			return null;
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x001545BC File Offset: 0x001527BC
		public void OnFireMissionOrder(TISpaceShipState target, TIDateTime currentTime)
		{
			if (this.weapon == null)
			{
				if (base.region.spaceDefenseFacility.weapon == null)
				{
					this.SetLaserDefenseWeaponTemplate();
				}
				ModuleDataEntry moduleDataEntry = new ModuleDataEntry(base.region.spaceDefenseFacility.weaponTemplate, 0);
				this.weapon = new BeamWeapon(base.region.spaceDefenseFacility, moduleDataEntry);
			}
			if (TIUtilities.RandomFloatValue() < 1f + this.TargetingBonus(base.region.spaceDefenseFacility.weaponTemplate, null) - target.ECMValue(base.region.nation.executiveFaction, null))
			{
				TINaturalSpaceObjectState ref_naturalSpaceObject = this.ref_naturalSpaceObject;
				if (((ref_naturalSpaceObject != null) ? ref_naturalSpaceObject.controller : null) != null && this.ref_naturalSpaceObject.controller.modelLink != null && this.ref_naturalSpaceObject.controller.modelLink.activeInHierarchy)
				{
					this.FacilityMarkerController.DisplaySTOBeam(target, currentTime);
				}
				StrategyShipController component = target.visualizerLink.transform.parent.GetComponent<StrategyShipController>();
				this.weapon.SetTarget_Strategy(component, component.ShipState.globalPositionAtTime(currentTime));
				for (int i = 0; i < 2; i++)
				{
					if (TIGameState.Valid(target))
					{
						BeamWeapon.Beam damageSource = this.weapon.GetDamageSource(this, target.fleet.bombardmentAltitude_km);
						float num = component.ApplyDamage(damageSource);
						if (component.ShipState.ShipDestroyed())
						{
							component.ShipState.fleet.AddToBombardmentLog(Loc.T("Bombard.Log.CounterfireKill", new object[]
							{
								currentTime.ToCustomTimeString(),
								this.displayName,
								this.weapon.weaponTemplate.displayName,
								component.ShipState.displayName,
								TIUtilities.FormatBigOrSmallNumber(damageSource.damage.amount, 1, 7, 0, false, false),
								TIUtilities.FormatBigOrSmallNumber(num, 1, 7, 0, false, false),
								base.region.nation.displayName
							}), currentTime);
							TINotificationQueueState.LogShipDestroyedInStrat(component.ShipState, base.region.ref_factions, component.ShipState.fleet.location, new Dictionary<TIFactionState, string> { 
							{
								component.ShipState.faction,
								component.ShipState.KillAllOfficersReport()
							} });
							TISpaceShipState shipState = component.ShipState;
							bool flag = true;
							CombatWeaponCarrierState attacker = damageSource.attacker;
							shipState.DestroyShip(flag, (attacker != null) ? attacker.GetFaction() : null);
						}
						else if (num > 0f)
						{
							component.ShipState.fleet.AddToBombardmentLog(Loc.T("Bombard.Log.CounterfireHit", new object[]
							{
								currentTime.ToCustomTimeString(),
								this.displayName,
								this.weapon.weaponTemplate.displayName,
								component.ShipState.displayName,
								TIUtilities.FormatBigOrSmallNumber(damageSource.damage.amount, 1, 7, 0, false, false),
								TIUtilities.FormatBigOrSmallNumber(num, 1, 7, 0, false, false),
								base.region.nation.displayName
							}), currentTime);
						}
						else
						{
							component.ShipState.fleet.AddToBombardmentLog(Loc.T("Bombard.Log.CounterfireAbsorbed", new object[]
							{
								currentTime.ToCustomTimeString(),
								this.displayName,
								this.weapon.weaponTemplate.displayName,
								component.ShipState.displayName,
								TIUtilities.FormatBigOrSmallNumber(damageSource.damage.amount, 1, 7, 0, false, false),
								base.region.nation.displayName
							}), currentTime);
						}
					}
				}
				return;
			}
			target.ref_fleet.AddToBombardmentLog(Loc.T("Bombard.Log.ECMPreventedCounterfire", new object[]
			{
				currentTime.ToCustomTimeString(),
				target.displayName
			}), currentTime);
		}

		// Token: 0x040024F9 RID: 9465
		[fsIgnore]
		public TILaserWeaponTemplate weaponTemplate;

		// Token: 0x040024FA RID: 9466
		public string weaponTemplateName;

		// Token: 0x040024FB RID: 9467
		private BeamWeapon weapon;

		// Token: 0x040024FC RID: 9468
		[SerializeField]
		private TIDateTime lastTimeFired;
	}
}
