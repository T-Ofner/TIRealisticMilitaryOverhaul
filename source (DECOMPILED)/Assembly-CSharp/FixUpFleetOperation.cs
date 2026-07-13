using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200032B RID: 811
public abstract class FixUpFleetOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000D95 RID: 3477 RVA: 0x000435F3 File Offset: 0x000417F3
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000D96 RID: 3478 RVA: 0x000435F6 File Offset: 0x000417F6
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000D97 RID: 3479 RVA: 0x000435F9 File Offset: 0x000417F9
	public override bool UseResourceCostDuration()
	{
		return true;
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x000435FC File Offset: 0x000417FC
	public override bool CanCancel()
	{
		return true;
	}

	// Token: 0x06000D99 RID: 3481 RVA: 0x000435FF File Offset: 0x000417FF
	public override bool CancelUponDepartHab()
	{
		return true;
	}

	// Token: 0x06000D9A RID: 3482 RVA: 0x00043602 File Offset: 0x00041802
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return -1f;
	}

	// Token: 0x06000D9B RID: 3483 RVA: 0x00043609 File Offset: 0x00041809
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Self);
	}

	// Token: 0x06000D9C RID: 3484 RVA: 0x00043615 File Offset: 0x00041815
	public override bool HasResourceCost()
	{
		return true;
	}

	// Token: 0x06000D9D RID: 3485 RVA: 0x00043618 File Offset: 0x00041818
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		return new List<TIGameState> { actorState };
	}

	// Token: 0x06000D9E RID: 3486 RVA: 0x00043626 File Offset: 0x00041826
	public override List<Type> BreakthroughOps()
	{
		return new List<Type>
		{
			typeof(CancelFleetOperation),
			typeof(MergeFleetOperation)
		};
	}

	// Token: 0x06000D9F RID: 3487 RVA: 0x00043650 File Offset: 0x00041850
	protected void HandlePartialCompletion(TISpaceFleetState fleet, TIDateTime opCompleteDate)
	{
		OperationData operationData = fleet.CurrentOperations().FirstOrDefault<OperationData>((OperationData x) => x.operation == this);
		TIDateTime tidateTime;
		if ((tidateTime = ((operationData != null) ? operationData.startDate : null) ?? null) == null)
		{
			IEnumerable<TISpaceShipState> enumerable = fleet.ships.Where<TISpaceShipState>((TISpaceShipState x) => x.plannedResupplyAndRepair.active);
			if (enumerable == null)
			{
				tidateTime = null;
			}
			else
			{
				tidateTime = enumerable.Max<TISpaceShipState, TIDateTime>((TISpaceShipState x) => x.plannedResupplyAndRepair.startDate);
			}
		}
		TIDateTime tidateTime2 = tidateTime;
		float num3;
		if (tidateTime2 != null)
		{
			double num;
			if (opCompleteDate == null)
			{
				num = (double)fleet.ships.Where<TISpaceShipState>((TISpaceShipState x) => x.plannedResupplyAndRepair.active).Sum<TISpaceShipState>((TISpaceShipState x) => x.plannedResupplyAndRepair.duration_days);
			}
			else
			{
				num = opCompleteDate.DifferenceInDays(tidateTime2);
			}
			double num2 = num;
			if (num2 > 0.0)
			{
				num3 = Mathf.Clamp((float)(TITimeState.Now().DifferenceInDays(tidateTime2) / num2), 0f, 1f);
			}
			else
			{
				num3 = 1f;
			}
		}
		else
		{
			num3 = 1f;
		}
		fleet.TruncateResupplyAndRepair(num3);
	}

	// Token: 0x06000DA0 RID: 3488 RVA: 0x00043788 File Offset: 0x00041988
	protected void CleanUpFleetRepairData(TISpaceFleetState fleet)
	{
		foreach (TISpaceShipState tispaceShipState in fleet.ships)
		{
			tispaceShipState.plannedResupplyAndRepair.ClearAllResupplyAndRepair();
		}
	}
}
