using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002AD RID: 685
public class WarOption : TIPolicyOption
{
	// Token: 0x06000993 RID: 2451 RVA: 0x00030029 File Offset: 0x0002E229
	public override PolicyType GetPolicyType()
	{
		return PolicyType.WarOption;
	}

	// Token: 0x06000994 RID: 2452 RVA: 0x0003002C File Offset: 0x0002E22C
	public override bool DegradesRelations()
	{
		return true;
	}

	// Token: 0x06000995 RID: 2453 RVA: 0x0003002F File Offset: 0x0002E22F
	public override bool Allowed(TINationState nationState)
	{
		return nationState.WarCapable && this.GetPossibleTargets(nationState).Count > 0;
	}

	// Token: 0x06000996 RID: 2454 RVA: 0x0003004C File Offset: 0x0002E24C
	public override IList<TIGameState> GetPossibleTargets(TINationState policyNation)
	{
		List<TIGameState> list = new List<TIGameState>(policyNation.ValidNewWarTargets().ConvertAll<TIGameState>((TINationState x) => x));
		foreach (TIWarState tiwarState in GameStateManager.GlobalValues().interstateWars)
		{
			if (policyNation.CanJoinExistingWarAsAttacker(tiwarState))
			{
				list.Add(tiwarState);
			}
			else if (policyNation.CanJoinExistingWarAsDefender(tiwarState))
			{
				list.Add(tiwarState);
			}
		}
		return list;
	}

	// Token: 0x06000997 RID: 2455 RVA: 0x000300F0 File Offset: 0x0002E2F0
	public override void OnPassage(TINationState enactingNation, TIGameState policyTarget)
	{
		if (policyTarget.isNationState)
		{
			enactingNation.DeclareFullWar(enactingNation.executiveFaction, policyTarget.ref_nation);
			if (enactingNation.executiveFaction != null && enactingNation.executiveFaction.isActivePlayer)
			{
				enactingNation.executiveFaction.UnlockAchievement("declareWar");
				return;
			}
		}
		else if (policyTarget.isWarState)
		{
			TIWarState ref_war = policyTarget.ref_war;
			if (enactingNation.CanJoinExistingWarAsAttacker(ref_war))
			{
				enactingNation.JoinWar(enactingNation.executiveFaction, ref_war.attacker, ref_war);
				return;
			}
			if (enactingNation.CanJoinExistingWarAsDefender(ref_war))
			{
				enactingNation.JoinWar(enactingNation.executiveFaction, ref_war.defender, ref_war);
			}
		}
	}

	// Token: 0x06000998 RID: 2456 RVA: 0x0003018C File Offset: 0x0002E38C
	public override void EnactPolicy(TINationState enactingNation, TIGameState policyTarget)
	{
		this.OnPassage(enactingNation, policyTarget);
		GameControl.eventManager.TriggerEvent(new NationRelationsChange(enactingNation), null, new object[] { enactingNation, policyTarget }.ToArray<object>());
		TINotificationQueueState.LogPolicyAdopted(this, enactingNation, policyTarget, null, this.Importance(enactingNation, policyTarget), "", "");
	}

	// Token: 0x06000999 RID: 2457 RVA: 0x000301E0 File Offset: 0x0002E3E0
	public override string GetConfirmPrompt(TINationState enactingNation, TIGameState target)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (target.isNationState)
		{
			TINationState ref_nation = target.ref_nation;
			List<TIGameState> list = new List<TIGameState>();
			list.Add(ref_nation);
			list.AddRange(ref_nation.WarCapableAllies);
			string text = TIUtilities.ConstructTextList(list, false, false);
			stringBuilder.Append(Loc.T(new StringBuilder(base.GetType().Name).Append(".confirmText").ToString(), new object[] { text }));
			List<TINationState> list2 = enactingNation.ProspectiveOffensiveAlliance(ref_nation, false);
			if (list2.Count > 0)
			{
				string text2 = TIUtilities.ConstructTextList(list2.ConvertAll<TIGameState>((TINationState x) => x), false, false);
				list2.Add(enactingNation);
				TINationState tinationState = list2.OrderByDescending<TINationState, float>((TINationState x) => x.militaryStrength).First<TINationState>();
				stringBuilder.Append(Loc.T("WarOption.confirmTextAlliance", new object[] { text2, tinationState.displayNameWithArticle }));
			}
			float num = enactingNation.CohesionLossFromDeclaringWar(ref_nation);
			if (num > 0f)
			{
				stringBuilder.Append(Loc.T("WarOption.cohesionEffect", new object[] { num.ToString("N2") }));
			}
		}
		else
		{
			TIWarState ref_war = target.ref_war;
			TINationState tinationState2;
			if (ref_war.attackingAlliance.SelectMany<TINationState, TINationState>((TINationState x) => x.allies).Contains(enactingNation))
			{
				tinationState2 = ref_war.attacker;
			}
			else
			{
				tinationState2 = ref_war.defender;
			}
			stringBuilder.Append(Loc.T("WarOption.joinWarConfirmText", new object[] { tinationState2.displayNameWithArticle, ref_war.displayNameWithArticle }));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x000303B3 File Offset: 0x0002E5B3
	public override int Importance(TINationState policyNation, TIGameState target)
	{
		return 2;
	}
}
