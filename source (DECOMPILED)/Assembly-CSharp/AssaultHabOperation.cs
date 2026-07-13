using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000334 RID: 820
public class AssaultHabOperation : TISpaceFleetOperationTemplate_Special, IContestedOperation
{
	// Token: 0x06000E01 RID: 3585 RVA: 0x000468B1 File Offset: 0x00044AB1
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000E02 RID: 3586 RVA: 0x000468B4 File Offset: 0x00044AB4
	public override int SortOrder()
	{
		return 4;
	}

	// Token: 0x06000E03 RID: 3587 RVA: 0x000468B7 File Offset: 0x00044AB7
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000E04 RID: 3588 RVA: 0x000468BA File Offset: 0x00044ABA
	public override List<SpecialModuleRule> RequiredCapability()
	{
		return new List<SpecialModuleRule> { SpecialModuleRule.Assault };
	}

	// Token: 0x06000E05 RID: 3589 RVA: 0x000468C8 File Offset: 0x00044AC8
	public override bool UpdatePropulsionOnComplete()
	{
		return false;
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x000468CB File Offset: 0x00044ACB
	public override bool CancelUponCombat()
	{
		return true;
	}

	// Token: 0x06000E07 RID: 3591 RVA: 0x000468D0 File Offset: 0x00044AD0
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

	// Token: 0x06000E08 RID: 3592 RVA: 0x00046918 File Offset: 0x00044B18
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		return ref_fleet.AssaultCombatValue(false) > 0f || (ref_fleet.dockedAtHab && ((ref_fleet.ref_hab.ref_faction == ref_fleet.faction && ref_fleet.dockedLocation.ref_hab.AssaultCombatValue(false) > 0f) || ref_fleet.ref_hab.AssaultCombatValueFromDockedFleets(ref_fleet.faction, false) > 0f));
	}

	// Token: 0x06000E09 RID: 3593 RVA: 0x00046994 File Offset: 0x00044B94
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return (float)target.ref_hab.tier + (float)target.ref_hab.OkayModules().Sum<TIHabModuleState>((TIHabModuleState x) => x.tier) * 0.041666668f;
	}

	// Token: 0x06000E0A RID: 3594 RVA: 0x000469E4 File Offset: 0x00044BE4
	public override bool CancelUponDepartHab()
	{
		return true;
	}

	// Token: 0x06000E0B RID: 3595 RVA: 0x000469E7 File Offset: 0x00044BE7
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Hab);
	}

	// Token: 0x06000E0C RID: 3596 RVA: 0x000469F4 File Offset: 0x00044BF4
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		if (!ref_fleet.transferAssigned && !ref_fleet.inCombatOrWaitingForCombat && base.ActorCanPerformOperation_PassInterruptCheck(actorState))
		{
			TIOrbitState orbitState = ref_fleet.orbitState;
			if (((orbitState != null && orbitState.interfaceOrbit) || (ref_fleet.dockedOrLanded && ref_fleet.ref_hab.ref_faction != ref_fleet.faction)) && this.GetPossibleTargets(ref_fleet, null).Count > 0)
			{
				return TIMissionCondition_SeizeSpaceAssetTroopsPresent.AvailableAssaultAssetsAtLocation(ref_fleet, null);
			}
		}
		return false;
	}

	// Token: 0x06000E0D RID: 3597 RVA: 0x00046A6E File Offset: 0x00044C6E
	public override bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate)
	{
		target.ref_hab.SetUnderAssault(actor, true, true);
		return base.OperationConfirmed(actor, target, opCompleteDate);
	}

	// Token: 0x06000E0E RID: 3598 RVA: 0x00046A88 File Offset: 0x00044C88
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		List<TIGameState> list = new List<TIGameState>();
		TISpaceFleetState fleet = actorState.ref_fleet;
		if (fleet.dockedAtHab && !fleet.ref_hab.ref_faction.permanentAlly(fleet.faction) && !fleet.ref_hab.underAssault)
		{
			list.Add(fleet.ref_hab);
		}
		else if (!fleet.landed && fleet.orbitState.interfaceOrbit)
		{
			list.AddRange(from x in fleet.orbitState.ref_spaceBody.occupiedHabSites
				where !x.hab.ref_faction.permanentAlly(fleet.faction) && !x.ref_hab.underAssault
				select x.hab);
		}
		else if (fleet.landed)
		{
			list.AddRange(fleet.ref_spaceBody.surfaceBases.Where<TIHabState>((TIHabState x) => !x.underAssault && !x.ref_faction.permanentAlly(fleet.faction) && x.ref_habSite.AdjacentSites().Contains(fleet.ref_habSite)));
		}
		TIHabState primaryHab = GameStateManager.AlienFaction().primaryHab;
		if (list.Contains(primaryHab) && primaryHab != null)
		{
			List<TIHabModuleState> list2 = primaryHab.OkayModules();
			if (list2.Count == 2)
			{
				if (list2.Any<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.coreModule))
				{
					if (list2.Any<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.SpecialRules.Contains(HabModuleSpecialRule.AlienWormhole)))
					{
						list.Remove(primaryHab);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06000E0F RID: 3599 RVA: 0x00046C30 File Offset: 0x00044E30
	public float GetSuccessChance(TIGameState actor, TIGameState defender)
	{
		TISpaceFleetState ref_fleet = actor.ref_fleet;
		TIFactionState ref_faction = actor.ref_faction;
		int missionControlShortage = ref_faction.MissionControlShortage;
		float num = ref_fleet.AssaultCombatValue(false);
		if (ref_fleet.dockedAtHab && ref_fleet.ref_hab.faction == ref_fleet.faction)
		{
			if (missionControlShortage <= 0 && ref_faction.DailyHabBoostShortage() <= 0f && !ref_faction.Insolvent)
			{
				num += actor.ref_fleet.ref_hab.AssaultCombatValue(false);
			}
			foreach (TISpaceFleetState tispaceFleetState in ref_fleet.ref_hab.dockedFleets)
			{
				if (tispaceFleetState != ref_fleet && tispaceFleetState.faction == ref_fleet.faction)
				{
					num += tispaceFleetState.AssaultCombatValue(false);
				}
			}
		}
		num -= (float)missionControlShortage;
		float num2 = defender.ref_hab.ModifiedDefenseCombatValue(defender.ref_hab.IsBase && !ref_fleet.landed);
		float num3 = num - num2;
		float num4 = 0.5f * Mathf.Pow(0.775f, Mathf.Abs(num3));
		if (num3 >= 0f)
		{
			num4 = 1f - num4;
		}
		return num4;
	}

	// Token: 0x06000E10 RID: 3600 RVA: 0x00046D7C File Offset: 0x00044F7C
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		if (!TIGameState.Valid(target))
		{
			return;
		}
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		TIHabState ref_hab = target.ref_hab;
		ref_hab.SetUnderAssault(actorState, false, false);
		if (!ref_fleet.transferAssigned && !ref_fleet.inCombatOrWaitingForCombat)
		{
			TIOrbitState orbitState = ref_fleet.orbitState;
			if (((orbitState != null && orbitState.interfaceOrbit) || ref_fleet.dockedOrLanded) && ref_hab.ref_faction != ref_fleet.faction)
			{
				TIFactionState ref_faction = actorState.ref_faction;
				TIFactionState ref_faction2 = target.ref_faction;
				if (ref_faction2 != null)
				{
					ref_faction2.GainFactionHate(ref_faction, TemplateManager.global.factionHateForHabAssaultOperationPerTier * (float)ref_hab.tier, false, "Hab Assault Operation", true);
				}
				float successChance = this.GetSuccessChance(ref_fleet, ref_hab);
				float num = TIUtilities.RandomFloatValue();
				TIMissionOutcome timissionOutcome;
				if (num <= successChance / 10f)
				{
					timissionOutcome = TIMissionOutcome.CriticalSuccess;
				}
				else if (num <= successChance)
				{
					timissionOutcome = TIMissionOutcome.Success;
				}
				else
				{
					float num2 = 1f - (1f - successChance) / 10f;
					if (num >= num2)
					{
						timissionOutcome = TIMissionOutcome.CriticalFailure;
					}
					else
					{
						timissionOutcome = TIMissionOutcome.Failure;
					}
				}
				if (ref_faction != null && ref_faction.isActivePlayer && ref_fleet.AssaultCombatValue(false) > 0f)
				{
					ref_fleet.faction.UnlockAchievement("assaultHabMarines");
				}
				List<TIOfficerState> list = new List<TIOfficerState>();
				List<TIOfficerState> list2 = new List<TIOfficerState>();
				List<TIOfficerState> list3 = new List<TIOfficerState>();
				List<TIOfficerState> list4 = new List<TIOfficerState>();
				ref_fleet.PostAssaultDamage(timissionOutcome, true);
				List<TIOfficerState> list5;
				list.AddRange(ref_fleet.PostAssaultPromotionsAndDeaths(timissionOutcome, true, out list5));
				list3.AddRange(list5);
				if (ref_fleet.dockedAtHab)
				{
					foreach (TISpaceFleetState tispaceFleetState in ref_fleet.ref_hab.dockedFleets)
					{
						if (ref_fleet != tispaceFleetState && ref_fleet.faction == tispaceFleetState.faction)
						{
							tispaceFleetState.PostAssaultDamage(timissionOutcome, true);
							List<TIOfficerState> list6;
							list.AddRange(tispaceFleetState.PostAssaultPromotionsAndDeaths(timissionOutcome, true, out list6));
							list3.AddRange(list6);
						}
					}
					if (ref_fleet.ref_hab.faction == ref_fleet.faction && ref_fleet.ref_hab.faction.MissionControlShortage <= 0 && ref_fleet.ref_hab.faction.DailyHabBoostShortage() <= 0f && !ref_fleet.ref_hab.faction.Insolvent)
					{
						ref_fleet.ref_hab.TakeDamageFromParticipatingInAssault_Offense(timissionOutcome, ref_hab.faction);
					}
				}
				ref_hab.TakeDamageFromParticipatingInAssault_Defense(timissionOutcome, ref_fleet.faction);
				foreach (TISpaceFleetState tispaceFleetState2 in ref_hab.dockedFleets)
				{
					if (tispaceFleetState2.faction == ref_faction2)
					{
						tispaceFleetState2.PostAssaultDamage(timissionOutcome, false);
						List<TIOfficerState> list7;
						list2.AddRange(tispaceFleetState2.PostAssaultPromotionsAndDeaths(timissionOutcome, false, out list7));
						list4.AddRange(list7);
					}
				}
				Dictionary<TIFactionState, string> dictionary = new Dictionary<TIFactionState, string>();
				if (list.Count > 0)
				{
					dictionary.Add(ref_faction, TIOfficerTemplate.BuildOfficerPromotionReport(list, ref_faction));
				}
				if (list3.Count > 0)
				{
					dictionary.Add(ref_faction, TIOfficerTemplate.BuildOfficerDeathsReport(list3, ref_faction));
					foreach (TIOfficerState tiofficerState in list3.ToList<TIOfficerState>())
					{
						tiofficerState.DeleteOfficer(true);
					}
				}
				if (list2.Count > 0)
				{
					dictionary.Add(ref_faction2, TIOfficerTemplate.BuildOfficerPromotionReport(list2, ref_faction2));
				}
				if (list4.Count > 0)
				{
					dictionary.Add(ref_faction2, TIOfficerTemplate.BuildOfficerDeathsReport(list4, ref_faction2));
					foreach (TIOfficerState tiofficerState2 in list4.ToList<TIOfficerState>())
					{
						tiofficerState2.DeleteOfficer(true);
					}
				}
				switch (timissionOutcome)
				{
				case TIMissionOutcome.CriticalFailure:
				case TIMissionOutcome.Failure:
					TINotificationQueueState.LogHabAssaultFailed(ref_fleet, ref_hab, dictionary, timissionOutcome);
					break;
				case TIMissionOutcome.Aborted:
					break;
				case TIMissionOutcome.Success:
					ref_hab.CaptureHab(ref_fleet.ref_faction, -1, false, false, dictionary);
					return;
				case TIMissionOutcome.CriticalSuccess:
					ref_hab.CaptureHab(ref_fleet.ref_faction, 0, false, false, dictionary);
					return;
				default:
					return;
				}
			}
		}
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x000471A4 File Offset: 0x000453A4
	public override void OnOperationCancel(TIGameState actorState, TIGameState target, TIDateTime opCompleteDate)
	{
		TIHabState ref_hab = target.ref_hab;
		if (ref_hab != null)
		{
			ref_hab.SetUnderAssault(actorState, false, false);
		}
		base.OnOperationCancel(actorState, target, opCompleteDate);
	}

	// Token: 0x06000E12 RID: 3602 RVA: 0x000471C3 File Offset: 0x000453C3
	public override bool Repeatable()
	{
		return true;
	}

	// Token: 0x04000E6D RID: 3693
	private const float assaultDurationPerTier_days = 0.041666668f;
}
