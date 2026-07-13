using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002E0 RID: 736
public class TIOperationTargeting_Region : TIOperationTargeting
{
	// Token: 0x06000B04 RID: 2820 RVA: 0x0003C974 File Offset: 0x0003AB74
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIRegionState) };
	}

	// Token: 0x06000B05 RID: 2821 RVA: 0x0003C98B File Offset: 0x0003AB8B
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.Dropdown;
	}

	// Token: 0x06000B06 RID: 2822 RVA: 0x0003C990 File Offset: 0x0003AB90
	public override void Activate(TIGameState forceTarget = null)
	{
		base.SetDefaultTarget(forceTarget);
		base.SetActivation(this);
		GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
		GameControl.eventManager.AddListener<RegionStateSelected>(new EventManager.EventDelegate<RegionStateSelected>(this.RegionSelectedForTargeting), null, null, true, false);
	}

	// Token: 0x06000B07 RID: 2823 RVA: 0x0003C9E3 File Offset: 0x0003ABE3
	public override void Shutdown()
	{
		base.SetShutdown();
		GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
		GameControl.eventManager.RemoveListener<RegionStateSelected>(new EventManager.EventDelegate<RegionStateSelected>(this.RegionSelectedForTargeting), null);
	}

	// Token: 0x06000B08 RID: 2824 RVA: 0x0003CA20 File Offset: 0x0003AC20
	private void RegionSelectedForTargeting(RegionStateSelected e)
	{
		base.AttemptSetTarget(e.region);
	}

	// Token: 0x06000B09 RID: 2825 RVA: 0x0003CA30 File Offset: 0x0003AC30
	public override TIGameState GetDefaultTarget()
	{
		if (this.actorState.isArmyState)
		{
			TIArmyState ref_army = this.actorState.ref_army;
			if (this.possibleTargets.Contains(ref_army.currentRegion))
			{
				return ref_army.currentRegion;
			}
			ICollection<TIGameState> possibleTargets = this.possibleTargets;
			TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
			if (possibleTargets.Contains((uiotherSelectedState != null) ? uiotherSelectedState.ref_region : null))
			{
				return GeneralControlsController.UIOtherSelectedState.ref_region;
			}
			foreach (TIRegionState tiregionState in ref_army.currentRegion.AdjacentRegions(false))
			{
				if (this.possibleTargets.Contains(tiregionState))
				{
					return tiregionState;
				}
			}
			if (this.possibleTargets.Count > 0)
			{
				return this.possibleTargets[0];
			}
			return null;
		}
		else
		{
			if (this.possibleTargets.Count <= 0)
			{
				return null;
			}
			if (this.possibleTargets.Contains(GeneralControlsController.UIOtherSelectedState))
			{
				return GeneralControlsController.UIOtherSelectedState;
			}
			return this.possibleTargets[0];
		}
	}
}
