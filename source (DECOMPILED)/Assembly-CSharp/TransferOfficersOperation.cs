using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200031E RID: 798
public class TransferOfficersOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000D06 RID: 3334 RVA: 0x00041B03 File Offset: 0x0003FD03
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000D07 RID: 3335 RVA: 0x00041B06 File Offset: 0x0003FD06
	public override int SortOrder()
	{
		return 30;
	}

	// Token: 0x06000D08 RID: 3336 RVA: 0x00041B0A File Offset: 0x0003FD0A
	public override bool UpdatePropulsionOnComplete()
	{
		return true;
	}

	// Token: 0x06000D09 RID: 3337 RVA: 0x00041B0D File Offset: 0x0003FD0D
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000D0A RID: 3338 RVA: 0x00041B10 File Offset: 0x0003FD10
	public static List<TIResourcesCost> ResourceCostOptions(Dictionary<TIOfficerState, OfficerCarrierState> plannedShipToShipTransfers)
	{
		TIResourcesCost tiresourcesCost = new TIResourcesCost();
		foreach (TIOfficerState tiofficerState in plannedShipToShipTransfers.Keys)
		{
			tiresourcesCost.SumCosts_NoDuration(tiofficerState.CostToTransfer(plannedShipToShipTransfers[tiofficerState]));
		}
		return new List<TIResourcesCost> { tiresourcesCost };
	}

	// Token: 0x06000D0B RID: 3339 RVA: 0x00041B84 File Offset: 0x0003FD84
	public override string GetDescription(TIGameState actorState = null, TIGameState target = null)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString(), new object[] { TemplateManager.global.officerTransferCostPerRank.ToString("N0") });
	}

	// Token: 0x06000D0C RID: 3340 RVA: 0x00041BD4 File Offset: 0x0003FDD4
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return actorState.ref_fleet.ships.Sum<TISpaceShipState>((TISpaceShipState x) => x.officers.Count) > 0 || (actorState.ref_fleet.dockedAtHab && actorState.ref_hab.faction == actorState.ref_fleet.faction && actorState.ref_hab.officersOnBoard.Count > 0);
	}

	// Token: 0x06000D0D RID: 3341 RVA: 0x00041C54 File Offset: 0x0003FE54
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return -1f;
	}

	// Token: 0x06000D0E RID: 3342 RVA: 0x00041C5C File Offset: 0x0003FE5C
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		if (this.OpVisibleToActor(actorState, target) && base.ActorCanPerformOperation_PassInterruptCheck(actorState) && !ref_fleet.transferAssigned && !ref_fleet.inCombatOrWaitingForCombat && (!ref_fleet.landed || !ref_fleet.underBombardment))
		{
			foreach (TISpaceShipState tispaceShipState in ref_fleet.ships)
			{
				using (List<TIOfficerState>.Enumerator enumerator2 = tispaceShipState.officers.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.AnyEligibleTransfers(true))
						{
							return true;
						}
					}
				}
			}
			if (!ref_fleet.dockedAtHab || !(ref_fleet.dockedLocation.ref_faction == ref_fleet.faction))
			{
				return false;
			}
			TIHabState ref_hab = ref_fleet.dockedLocation.ref_hab;
			if (ref_hab.officersOnBoard.Count <= 0)
			{
				return false;
			}
			if (ref_hab.officersOnBoard.Any<TIOfficerState>((TIOfficerState x) => x.AnyEligibleTransfers(true)))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	// Token: 0x06000D0F RID: 3343 RVA: 0x00041DA4 File Offset: 0x0003FFA4
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_SelfTransferOfficers);
	}

	// Token: 0x06000D10 RID: 3344 RVA: 0x00041DB0 File Offset: 0x0003FFB0
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000D11 RID: 3345 RVA: 0x00041DBE File Offset: 0x0003FFBE
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		actorState.ref_fleet.ExecuteOfficerTransferPlan();
	}

	// Token: 0x04000E63 RID: 3683
	public Dictionary<TIOfficerState, OfficerCarrierState> plannedShipToShipTransfers;
}
