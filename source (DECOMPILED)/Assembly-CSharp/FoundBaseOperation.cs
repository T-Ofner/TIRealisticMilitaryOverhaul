using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000344 RID: 836
public abstract class FoundBaseOperation : FoundHabOperation
{
	// Token: 0x06000E8C RID: 3724 RVA: 0x00048984 File Offset: 0x00046B84
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		TIFactionState ref_faction = actorState.ref_faction;
		if ((targetState.isSpaceBodyState || targetState.isHabSiteState) && targetState.ref_spaceBody.habSites.Length != 0)
		{
			TISpaceBodyState ref_spaceBody = targetState.ref_spaceBody;
			if (ref_spaceBody != null && ref_faction.EligibleForFoundingBase(ref_spaceBody) && TIEffectsState.CheckForAnyEffectInContext(this.GetRequiredConstructionTechEffectContext(), actorState))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000E8D RID: 3725 RVA: 0x000489E0 File Offset: 0x00046BE0
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return defaultTarget.ref_spaceBody.vacantHabSites.ToList<TIHabSiteState>().ConvertAll<TIGameState>((TIHabSiteState x) => x);
	}

	// Token: 0x06000E8E RID: 3726 RVA: 0x00048A16 File Offset: 0x00046C16
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_HabSite);
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x00048A22 File Offset: 0x00046C22
	public override bool OnOperationConfirm(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost, Trajectory trajectory = null)
	{
		if (resourcesCost == null)
		{
			Log.Error("Null resources cost passed to FoundBaseOperation.OnOperationConfirm", Array.Empty<object>());
			return false;
		}
		this.deliveryDuration_days = resourcesCost.completionTime_days;
		if (base.OnOperationConfirm(actorState, target, resourcesCost, trajectory))
		{
			target.ref_habSite.MarkPendingHab();
			return true;
		}
		return false;
	}

	// Token: 0x06000E90 RID: 3728 RVA: 0x00048A60 File Offset: 0x00046C60
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		TIHabSiteState ref_habSite = target.ref_habSite;
		ref_habSite.FoundHab();
		base.FoundHab(actorState.ref_faction, ref_habSite, this.GetTier());
	}
}
