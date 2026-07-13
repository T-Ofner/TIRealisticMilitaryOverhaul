using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002F5 RID: 757
public class DeployArmyOperation_OpenTarget : DeployArmyOperation
{
	// Token: 0x06000BC1 RID: 3009 RVA: 0x0003EC24 File Offset: 0x0003CE24
	public DeployArmyOperation_OpenTarget(bool allowJournies_ = false)
		: base(false)
	{
		base.JourneyMode = allowJournies_;
	}

	// Token: 0x06000BC2 RID: 3010 RVA: 0x0003EC34 File Offset: 0x0003CE34
	public static List<TIGameState> GetPossibleTargets(TIGameState actorState, bool allowJournies)
	{
		if (!actorState.isArmyState || actorState.ref_army.atSea)
		{
			return new List<TIGameState>();
		}
		TIArmyState ref_army = actorState.ref_army;
		if (allowJournies)
		{
			return ref_army.ReachableRegions.Cast<TIGameState>().ToList<TIGameState>();
		}
		return TIArmyState.OneStepValidDestinationRegions(ref_army, ref_army.currentRegion, ref_army.IsMoving).Cast<TIGameState>().ToList<TIGameState>();
	}

	// Token: 0x06000BC3 RID: 3011 RVA: 0x0003EC93 File Offset: 0x0003CE93
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return DeployArmyOperation_OpenTarget.GetPossibleTargets(actorState, base.JourneyMode);
	}

	// Token: 0x06000BC4 RID: 3012 RVA: 0x0003ECA4 File Offset: 0x0003CEA4
	public override string GetDescription(TIGameState actorState = null, TIGameState target = null)
	{
		OperationCanvasController singleton = OperationCanvasController.Singleton;
		bool flag;
		if (singleton == null)
		{
			flag = false;
		}
		else
		{
			List<TIArmyState> armyGroup = singleton.armyGroup;
			int? num = ((armyGroup != null) ? new int?(armyGroup.Count) : null);
			int num2 = 1;
			flag = (num.GetValueOrDefault() > num2) & (num != null);
		}
		if (flag)
		{
			return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").Append(".group").ToString());
		}
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString());
	}
}
