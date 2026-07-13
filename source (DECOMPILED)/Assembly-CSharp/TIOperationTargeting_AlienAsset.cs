using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002E2 RID: 738
public class TIOperationTargeting_AlienAsset : TIOperationTargeting
{
	// Token: 0x06000B12 RID: 2834 RVA: 0x0003CC67 File Offset: 0x0003AE67
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIOperationTargeting_AlienAsset) };
	}

	// Token: 0x06000B13 RID: 2835 RVA: 0x0003CC7E File Offset: 0x0003AE7E
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.Dropdown;
	}

	// Token: 0x06000B14 RID: 2836 RVA: 0x0003CC84 File Offset: 0x0003AE84
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetDefaultTarget(forceTarget);
			base.SetActivation(this);
			TIArmyState tiarmyState = this.actorState as TIArmyState;
			if (tiarmyState != null)
			{
				GameControl.eventManager.TriggerEvent(new ArmyTargetSpaceFacilities(tiarmyState, this.operationType), null, Array.Empty<object>());
			}
			GameControl.eventManager.AddListener<AlienAssetTargetSelected>(new EventManager.EventDelegate<AlienAssetTargetSelected>(this.AlienAssetSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x06000B15 RID: 2837 RVA: 0x0003CCF2 File Offset: 0x0003AEF2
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

	// Token: 0x06000B16 RID: 2838 RVA: 0x0003CD2D File Offset: 0x0003AF2D
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetAlienAssets(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<AlienAssetTargetSelected>(new EventManager.EventDelegate<AlienAssetTargetSelected>(this.AlienAssetSelectedForTargeting), null);
		}
	}

	// Token: 0x06000B17 RID: 2839 RVA: 0x0003CD69 File Offset: 0x0003AF69
	private void AlienAssetSelectedForTargeting(AlienAssetTargetSelected e)
	{
		base.AttemptSetTarget(e.alienAsset);
	}
}
