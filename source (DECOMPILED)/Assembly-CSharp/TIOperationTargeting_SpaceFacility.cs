using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002E1 RID: 737
public class TIOperationTargeting_SpaceFacility : TIOperationTargeting
{
	// Token: 0x06000B0B RID: 2827 RVA: 0x0003CB50 File Offset: 0x0003AD50
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIRegionSpaceFacilityState) };
	}

	// Token: 0x06000B0C RID: 2828 RVA: 0x0003CB67 File Offset: 0x0003AD67
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.Dropdown;
	}

	// Token: 0x06000B0D RID: 2829 RVA: 0x0003CB6C File Offset: 0x0003AD6C
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetDefaultTarget(forceTarget);
			TIArmyState tiarmyState = this.actorState as TIArmyState;
			if (tiarmyState != null)
			{
				GameControl.eventManager.TriggerEvent(new ArmyTargetSpaceFacilities(tiarmyState, this.operationType), null, Array.Empty<object>());
			}
			GameControl.eventManager.AddListener<SpaceFacilityMapObjectSelected>(new EventManager.EventDelegate<SpaceFacilityMapObjectSelected>(this.SpaceFacilitySelectedForTargeting), null, null, true, false);
			base.SetActivation(this);
		}
	}

	// Token: 0x06000B0E RID: 2830 RVA: 0x0003CBDA File Offset: 0x0003ADDA
	public override void Shutdown()
	{
		if (base.activated)
		{
			GameControl.eventManager.TriggerEvent(new DeTargetSpaceFacilities(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<SpaceFacilityMapObjectSelected>(new EventManager.EventDelegate<SpaceFacilityMapObjectSelected>(this.SpaceFacilitySelectedForTargeting), null);
			base.SetShutdown();
		}
	}

	// Token: 0x06000B0F RID: 2831 RVA: 0x0003CC16 File Offset: 0x0003AE16
	private void SpaceFacilitySelectedForTargeting(SpaceFacilityMapObjectSelected e)
	{
		base.AttemptSetTarget(e.regionSpaceFacility);
	}

	// Token: 0x06000B10 RID: 2832 RVA: 0x0003CC24 File Offset: 0x0003AE24
	public override TIGameState GetDefaultTarget()
	{
		if (this.possibleTargets.Count <= 0)
		{
			return this.currentTarget;
		}
		if (this.possibleTargets.Contains(GeneralControlsController.UIOtherSelectedState))
		{
			return GeneralControlsController.UIOtherSelectedState;
		}
		return this.possibleTargets[0];
	}
}
