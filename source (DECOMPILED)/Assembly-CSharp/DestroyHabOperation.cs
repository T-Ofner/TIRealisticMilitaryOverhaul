using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000332 RID: 818
public class DestroyHabOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000DEE RID: 3566 RVA: 0x00046407 File Offset: 0x00044607
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000DEF RID: 3567 RVA: 0x0004640A File Offset: 0x0004460A
	public override bool UpdatePropulsionOnComplete()
	{
		return false;
	}

	// Token: 0x06000DF0 RID: 3568 RVA: 0x0004640D File Offset: 0x0004460D
	public override bool CancelUponCombat()
	{
		return true;
	}

	// Token: 0x06000DF1 RID: 3569 RVA: 0x00046410 File Offset: 0x00044610
	public override int SortOrder()
	{
		return 5;
	}

	// Token: 0x06000DF2 RID: 3570 RVA: 0x00046413 File Offset: 0x00044613
	public override bool CanCancel()
	{
		return true;
	}

	// Token: 0x06000DF3 RID: 3571 RVA: 0x00046416 File Offset: 0x00044616
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000DF4 RID: 3572 RVA: 0x00046419 File Offset: 0x00044619
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Hab);
	}

	// Token: 0x06000DF5 RID: 3573 RVA: 0x00046428 File Offset: 0x00044628
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		if (!actorState.ref_fleet.transferAssigned)
		{
			return actorState.ref_fleet.ships.Any<TISpaceShipState>((TISpaceShipState x) => x.AnyWeaponCanFire()) || actorState.ref_fleet.AssaultCombatValue(false) > 0f;
		}
		return false;
	}

	// Token: 0x06000DF6 RID: 3574 RVA: 0x0004648C File Offset: 0x0004468C
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return !actorState.ref_fleet.inCombatOrWaitingForCombat && actorState.ref_fleet.dockedAtHab && !actorState.ref_hab.faction.permanentAlly(actorState.ref_faction) && !actorState.ref_fleet.ref_hab.underAssault && base.ActorCanPerformOperation_PassInterruptCheck(actorState) && (actorState.ref_hab.IsStation || actorState.ref_fleet.AssaultCombatValue(false) > 0f);
	}

	// Token: 0x06000DF7 RID: 3575 RVA: 0x0004650A File Offset: 0x0004470A
	public override bool CancelUponDepartHab()
	{
		return true;
	}

	// Token: 0x06000DF8 RID: 3576 RVA: 0x0004650D File Offset: 0x0004470D
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return (float)target.ref_hab.OkayModules().Sum<TIHabModuleState>((TIHabModuleState x) => x.tier) * 0.010416667f;
	}

	// Token: 0x06000DF9 RID: 3577 RVA: 0x00046545 File Offset: 0x00044745
	public override bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate)
	{
		target.ref_hab.SetUnderAssault(actor, true, false);
		return base.OperationConfirmed(actor, target, opCompleteDate);
	}

	// Token: 0x06000DFA RID: 3578 RVA: 0x00046560 File Offset: 0x00044760
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		List<TIGameState> list = new List<TIGameState>();
		if (actorState != null && actorState.ref_fleet.dockedAtHab && !actorState.ref_fleet.ref_hab.ref_faction.permanentAlly(actorState.ref_faction) && !actorState.ref_fleet.ref_hab.underAssault)
		{
			list.Add(actorState.ref_fleet.ref_hab);
		}
		return list;
	}

	// Token: 0x06000DFB RID: 3579 RVA: 0x000465CC File Offset: 0x000447CC
	public override bool WarnTarget(TIGameState target)
	{
		if (target == null)
		{
			return false;
		}
		TIHabState ref_hab = target.ref_hab;
		int? num = ((ref_hab != null) ? new int?(ref_hab.AtrocitiesFromDestruction()) : null);
		int num2 = 0;
		return (num.GetValueOrDefault() > num2) & (num != null);
	}

	// Token: 0x06000DFC RID: 3580 RVA: 0x00046614 File Offset: 0x00044814
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		if (TIGameState.Valid(target))
		{
			TIFactionState ref_faction = actorState.ref_faction;
			TIHabState ref_hab = target.ref_hab;
			if (ref_hab != null)
			{
				if (ref_hab.crew > 0)
				{
					if (ref_hab.IsAlien())
					{
						ref_faction.CompleteMilestone(CampaignMilestone.AccessAlienTech);
					}
					else if (ref_faction.IsAlienFaction)
					{
						ref_faction.GainIntel(ref_hab.faction, (float)(20 * ref_hab.tier), null, false);
					}
				}
				ref_hab.SetUnderAssault(actorState, false, false);
				ref_hab.DestroyHab(ref_faction, 0.1f, false, actorState.ref_fleet, 0f);
			}
		}
	}

	// Token: 0x06000DFD RID: 3581 RVA: 0x0004669C File Offset: 0x0004489C
	public override void OnOperationCancel(TIGameState actorState, TIGameState target, TIDateTime opCompleteDate)
	{
		TIHabState ref_hab = target.ref_hab;
		ref_hab.SetUnderAssault(actorState, false, false);
		float duration_days = this.GetDuration_days(actorState, target, null);
		TIDateTime tidateTime = new TIDateTime(opCompleteDate);
		tidateTime.AddDays(-duration_days);
		float num = Mathf.Clamp01((float)TITimeState.Now().DifferenceInDays(tidateTime) / duration_days);
		float num2 = (float)(ref_hab.OkayModules().Sum<TIHabModuleState>((TIHabModuleState x) => x.tier) - ref_hab.tier) * num;
		foreach (TIHabModuleState tihabModuleState in ref_hab.OkayModules().Shuffle<TIHabModuleState>())
		{
			if (tihabModuleState != ref_hab.coreModule && num2 >= (float)tihabModuleState.tier)
			{
				ref_hab.DestroyModule(actorState.ref_faction, tihabModuleState, false, true, false, 1f, true, false);
				num2 -= (float)tihabModuleState.tier;
			}
			if (num2 <= 0f)
			{
				break;
			}
		}
		ref_hab.UpdatePowerManagement(false, null, ref_hab.faction.player.isAI);
		base.OnOperationCancel(actorState, target, opCompleteDate);
	}

	// Token: 0x06000DFE RID: 3582 RVA: 0x000467D0 File Offset: 0x000449D0
	public override string GetDescription(TIGameState actorState = null, TIGameState target = null)
	{
		List<TIGameState> possibleTargets = this.GetPossibleTargets(actorState, null);
		StringBuilder stringBuilder = new StringBuilder(Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString()));
		if (possibleTargets.Count > 0)
		{
			int num = possibleTargets[0].ref_hab.AtrocitiesFromDestruction();
			if (num == 1)
			{
				stringBuilder.Append(Loc.T(new StringBuilder(base.GetType().Name).Append(".description2").ToString()));
			}
			else if (num > 1)
			{
				stringBuilder.Append(Loc.T(new StringBuilder(base.GetType().Name).Append(".description3").ToString(), new object[] { num.ToString("N0") }));
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04000E6C RID: 3692
	private const float destroyDurationPerTier_days = 0.010416667f;
}
