using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200033B RID: 827
public abstract class LaunchMultipleProbesOperation : TISpaceBodyOperationTemplate
{
	// Token: 0x06000E54 RID: 3668 RVA: 0x00047FB5 File Offset: 0x000461B5
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000E55 RID: 3669 RVA: 0x00047FB8 File Offset: 0x000461B8
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Presupplied);
	}

	// Token: 0x06000E56 RID: 3670 RVA: 0x00047FC4 File Offset: 0x000461C4
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0f;
	}

	// Token: 0x06000E57 RID: 3671 RVA: 0x00047FCB File Offset: 0x000461CB
	public override bool HasResourceCost()
	{
		return false;
	}

	// Token: 0x06000E58 RID: 3672 RVA: 0x00047FCE File Offset: 0x000461CE
	public override int SortOrder()
	{
		return 0;
	}

	// Token: 0x06000E59 RID: 3673 RVA: 0x00047FD1 File Offset: 0x000461D1
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return false;
	}

	// Token: 0x06000E5A RID: 3674 RVA: 0x00047FD4 File Offset: 0x000461D4
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return false;
	}

	// Token: 0x06000E5B RID: 3675 RVA: 0x00047FD8 File Offset: 0x000461D8
	public override List<TIResourcesCost> ResourceCostOptions(TIFactionState faction, TIGameState target, TIGameState actor, bool checkCanAfford = true)
	{
		LaunchProbeOperation launchProbeOperation = new LaunchProbeOperation();
		TIResourcesCost tiresourcesCost = new TIResourcesCost();
		Func<TIResourcesCost, bool> <>9__1;
		foreach (TIGameState tigameState in this.GetPossibleTargets(faction, null))
		{
			List<TIResourcesCost> list = (from x in launchProbeOperation.ResourceCostOptions(faction, tigameState, faction, false)
				where x.anyDebit
				select x).ToList<TIResourcesCost>();
			if (list.Count > 0)
			{
				IEnumerable<TIResourcesCost> enumerable = list;
				Func<TIResourcesCost, bool> func;
				if ((func = <>9__1) == null)
				{
					func = (<>9__1 = (TIResourcesCost x) => x.CanAfford(faction, 1f, null, float.PositiveInfinity));
				}
				list = enumerable.OrderByDescending<TIResourcesCost, bool>(func).ThenBy<TIResourcesCost, float>((TIResourcesCost x) => x.completionTime_days).ThenBy<TIResourcesCost, float>((TIResourcesCost x) => x.GetSingleCostValue(FactionResource.Boost))
					.ToList<TIResourcesCost>();
				tiresourcesCost.SumCosts_NoDuration(list[0]);
			}
		}
		return new List<TIResourcesCost> { tiresourcesCost };
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x0004812C File Offset: 0x0004632C
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		LaunchProbeOperation launchProbeOperation = new LaunchProbeOperation();
		Func<TIResourcesCost, bool> <>9__0;
		foreach (TIGameState tigameState in this.GetPossibleTargets(actorState, null))
		{
			List<TIResourcesCost> list = launchProbeOperation.ResourceCostOptions(actorState.ref_faction, tigameState, actorState.ref_faction, false);
			if (list.Count > 0)
			{
				IEnumerable<TIResourcesCost> enumerable = list;
				Func<TIResourcesCost, bool> func;
				if ((func = <>9__0) == null)
				{
					func = (<>9__0 = (TIResourcesCost x) => x.CanAfford(actorState.ref_faction, 1f, null, float.PositiveInfinity));
				}
				list = enumerable.OrderByDescending<TIResourcesCost, bool>(func).ThenBy<TIResourcesCost, float>((TIResourcesCost x) => x.completionTime_days).ThenBy<TIResourcesCost, float>((TIResourcesCost x) => x.GetSingleCostValue(FactionResource.Boost))
					.ToList<TIResourcesCost>();
				TIResourcesCost tiresourcesCost = new TIResourcesCost();
				tiresourcesCost.SetCompletionTime_Days(list[0].completionTime_days);
				launchProbeOperation.OnOperationConfirm(actorState, tigameState, tiresourcesCost, null);
			}
		}
	}
}
