using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200027B RID: 635
public class TIMissionTargeting_AlienAsset : TIMissionTargeting
{
	// Token: 0x06000877 RID: 2167 RVA: 0x00027ACE File Offset: 0x00025CCE
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIRegionAlienAssetState) };
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x00027AE8 File Offset: 0x00025CE8
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.TriggerEvent(new CouncilorTargetAlienAsset(this.councilor, base.missionTemplate), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<AlienAssetTargetSelected>(new EventManager.EventDelegate<AlienAssetTargetSelected>(this.AlienAssetSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x00027B67 File Offset: 0x00025D67
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetAlienAssets(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<AlienAssetTargetSelected>(new EventManager.EventDelegate<AlienAssetTargetSelected>(this.AlienAssetSelectedForTargeting), null);
		}
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x00027BA3 File Offset: 0x00025DA3
	private void AlienAssetSelectedForTargeting(AlienAssetTargetSelected e)
	{
		base.SetTarget(e.alienAsset);
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x00027BB4 File Offset: 0x00025DB4
	public override TIGameState GetDefaultTarget()
	{
		ICollection<TIGameState> possibleTargets = this.possibleTargets;
		TIMissionState activeMission = this.councilor.activeMission;
		if (!possibleTargets.Contains((activeMission != null) ? activeMission.target : null))
		{
			foreach (TIGameState tigameState in this.possibleTargets)
			{
				if (tigameState.ref_region == this.councilor.location)
				{
					return tigameState.ref_regionAlienAsset;
				}
			}
			if (this.possibleTargets.Contains(GeneralControlsController.UIOtherSelectedState))
			{
				return GeneralControlsController.UIOtherSelectedState;
			}
			return base.GetDefaultTarget();
		}
		TIMissionState activeMission2 = this.councilor.activeMission;
		if (activeMission2 == null)
		{
			return null;
		}
		return activeMission2.target;
	}
}
