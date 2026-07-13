using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;

// Token: 0x020002EB RID: 747
public class TIOperationTargeting_Bombardment : TIOperationTargeting
{
	// Token: 0x06000B50 RID: 2896 RVA: 0x0003D974 File Offset: 0x0003BB74
	public override List<Type> TargetedGameStates()
	{
		return new List<Type>
		{
			typeof(TIHabState),
			typeof(TISpaceFleetState),
			typeof(TIRegionState),
			typeof(TIRegionSpaceFacilityState),
			typeof(TIArmyState),
			typeof(TIRegionAlienFacilityState),
			typeof(TIRegionUFOLandingState)
		};
	}

	// Token: 0x06000B51 RID: 2897 RVA: 0x0003D9F6 File Offset: 0x0003BBF6
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.Dropdown;
	}

	// Token: 0x06000B52 RID: 2898 RVA: 0x0003D9FC File Offset: 0x0003BBFC
	public override void Init(IOperation operationType, TIGameState actorState, TIGameState defaultTarget = null)
	{
		this.operationType = operationType;
		this.actorState = actorState;
		this.fleet = actorState as TISpaceFleetState;
		this.faction = this.fleet.faction;
		this.spaceBody = this.fleet.barycenter.ref_spaceBody;
		this.possibleTargets = operationType.GetPossibleTargets(actorState, defaultTarget);
	}

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x06000B53 RID: 2899 RVA: 0x0003DA58 File Offset: 0x0003BC58
	public override bool forceMap
	{
		get
		{
			return this.spaceBody.isEarth;
		}
	}

	// Token: 0x06000B54 RID: 2900 RVA: 0x0003DA68 File Offset: 0x0003BC68
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			base.SetDefaultTarget(forceTarget ?? (this.possibleTargets.Contains(GeneralControlsController.UIOtherSelectedState) ? GeneralControlsController.UIOtherSelectedState : null));
			if (this.spaceBody.isEarth)
			{
				SpaceObjectSelection.SelectSpaceObject(GameControl.control.viewMgr.earthObject, false, false, false);
				GameControl.eventManager.AddListener<AlienAssetTargetSelected>(new EventManager.EventDelegate<AlienAssetTargetSelected>(this.AlienAssetSelectedForTargeting), null, null, true, false);
				GameControl.eventManager.AddListener<ArmyMapItemSelected>(new EventManager.EventDelegate<ArmyMapItemSelected>(this.ArmySelectedForTargeting), null, null, true, false);
				GameControl.eventManager.AddListener<RegionStateSelected>(new EventManager.EventDelegate<RegionStateSelected>(this.RegionSelectedForTargeting), null, null, true, false);
				GameControl.eventManager.AddListener<SpaceFacilityMapObjectSelected>(new EventManager.EventDelegate<SpaceFacilityMapObjectSelected>(this.SpaceFacilitySelectedForTargeting), null, null, true, false);
				return;
			}
			GameControl.eventManager.AddListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<FleetTargetSelectedEvent>(new EventManager.EventDelegate<FleetTargetSelectedEvent>(this.FleetSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x06000B55 RID: 2901 RVA: 0x0003DB70 File Offset: 0x0003BD70
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			if (this.spaceBody.isEarth)
			{
				GameControl.eventManager.RemoveListener<AlienAssetTargetSelected>(new EventManager.EventDelegate<AlienAssetTargetSelected>(this.AlienAssetSelectedForTargeting), null);
				GameControl.eventManager.RemoveListener<ArmyMapItemSelected>(new EventManager.EventDelegate<ArmyMapItemSelected>(this.ArmySelectedForTargeting), null);
				GameControl.eventManager.RemoveListener<RegionStateSelected>(new EventManager.EventDelegate<RegionStateSelected>(this.RegionSelectedForTargeting), null);
				GameControl.eventManager.RemoveListener<SpaceFacilityMapObjectSelected>(new EventManager.EventDelegate<SpaceFacilityMapObjectSelected>(this.SpaceFacilitySelectedForTargeting), null);
				return;
			}
			GameControl.eventManager.RemoveListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<FleetTargetSelectedEvent>(new EventManager.EventDelegate<FleetTargetSelectedEvent>(this.FleetSelectedForTargeting), null);
		}
	}

	// Token: 0x06000B56 RID: 2902 RVA: 0x0003DC26 File Offset: 0x0003BE26
	public override TIGameState GetDefaultTarget()
	{
		if (this.possibleTargets.Contains(GeneralControlsController.UIOtherSelectedState))
		{
			return GeneralControlsController.UIOtherSelectedState;
		}
		return this.possibleTargets[0];
	}

	// Token: 0x06000B57 RID: 2903 RVA: 0x0003DC4C File Offset: 0x0003BE4C
	private void HabSelectedForTargeting(HabSelectedEvent e)
	{
		base.AttemptSetTarget(e.hab);
	}

	// Token: 0x06000B58 RID: 2904 RVA: 0x0003DC5A File Offset: 0x0003BE5A
	private void FleetSelectedForTargeting(FleetTargetSelectedEvent e)
	{
		base.AttemptSetTarget(e.targetedFleet);
	}

	// Token: 0x06000B59 RID: 2905 RVA: 0x0003DC68 File Offset: 0x0003BE68
	private void ArmySelectedForTargeting(ArmyMapItemSelected e)
	{
		base.AttemptSetTarget(e.army);
	}

	// Token: 0x06000B5A RID: 2906 RVA: 0x0003DC76 File Offset: 0x0003BE76
	private void AlienAssetSelectedForTargeting(AlienAssetTargetSelected e)
	{
		base.AttemptSetTarget(e.alienAsset);
	}

	// Token: 0x06000B5B RID: 2907 RVA: 0x0003DC84 File Offset: 0x0003BE84
	private void RegionSelectedForTargeting(RegionStateSelected e)
	{
		base.AttemptSetTarget(e.region);
	}

	// Token: 0x06000B5C RID: 2908 RVA: 0x0003DC92 File Offset: 0x0003BE92
	private void SpaceFacilitySelectedForTargeting(SpaceFacilityMapObjectSelected e)
	{
		base.AttemptSetTarget(e.regionSpaceFacility);
	}

	// Token: 0x04000E48 RID: 3656
	private TISpaceBodyState spaceBody;

	// Token: 0x04000E49 RID: 3657
	private TIFactionState faction;

	// Token: 0x04000E4A RID: 3658
	private TISpaceFleetState fleet;
}
