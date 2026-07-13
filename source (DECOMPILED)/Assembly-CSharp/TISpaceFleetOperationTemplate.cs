using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Systems.GameTime;

// Token: 0x02000301 RID: 769
public abstract class TISpaceFleetOperationTemplate : TIOperationTemplate
{
	// Token: 0x06000C49 RID: 3145 RVA: 0x00040091 File Offset: 0x0003E291
	public virtual bool ExecuteUponCancel()
	{
		return false;
	}

	// Token: 0x06000C4A RID: 3146 RVA: 0x00040094 File Offset: 0x0003E294
	public virtual bool CanCancel()
	{
		return false;
	}

	// Token: 0x06000C4B RID: 3147 RVA: 0x00040097 File Offset: 0x0003E297
	public virtual bool isAlien()
	{
		return false;
	}

	// Token: 0x06000C4C RID: 3148 RVA: 0x0004009A File Offset: 0x0003E29A
	public virtual bool UpdatePropulsionOnComplete()
	{
		return true;
	}

	// Token: 0x06000C4D RID: 3149 RVA: 0x0004009D File Offset: 0x0003E29D
	public virtual bool MustAcceptCombat()
	{
		return false;
	}

	// Token: 0x06000C4E RID: 3150 RVA: 0x000400A0 File Offset: 0x0003E2A0
	public override bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate)
	{
		if (actor.isSpaceFleetState)
		{
			TISpaceFleetState ref_fleet = actor.ref_fleet;
			ref_fleet.currentOperations.Add(new OperationData(this, target, TITimeState.Now(), opCompleteDate));
			ref_fleet.currentOperations.OrderBy<OperationData, TIDateTime>((OperationData s) => s.completionDate);
			string fleetOperationCompleteName = ref_fleet.fleetOperationCompleteName;
			TITimeEvent.CreateNewTimeEvent(opCompleteDate, ref_fleet, target, this, fleetOperationCompleteName, true, false, TITimeQueueRepeatType.None, 1, true, false);
			GameControl.eventManager.TriggerEvent(new StartFleetOperation(actor, this, target), null, (from x in new object[] { actor, target }.Distinct<object>()
				where x != null
				select x).ToArray<object>());
			return true;
		}
		return false;
	}

	// Token: 0x06000C4F RID: 3151 RVA: 0x0004016C File Offset: 0x0003E36C
	public virtual List<Type> BreakthroughOps()
	{
		return new List<Type>();
	}

	// Token: 0x06000C50 RID: 3152 RVA: 0x00040173 File Offset: 0x0003E373
	public virtual bool CancelUponCombat()
	{
		return false;
	}

	// Token: 0x06000C51 RID: 3153 RVA: 0x00040176 File Offset: 0x0003E376
	public virtual bool CancelUponDepartHab()
	{
		return false;
	}

	// Token: 0x06000C52 RID: 3154 RVA: 0x0004017C File Offset: 0x0003E37C
	public override void OnOperationCancel(TIGameState actorState, TIGameState target, TIDateTime opCompleteDate)
	{
		base.OnOperationCancel(actorState, target, opCompleteDate);
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		if (this.GetOperationTiming() != OperationTiming.InstantExecution && ref_fleet != null && !ref_fleet.deleted)
		{
			GameTimeManager.Singleton.CancelTimeEvent(ref_fleet.fleetOperationCompleteName, actorState, target, this, opCompleteDate);
		}
	}

	// Token: 0x06000C53 RID: 3155 RVA: 0x000401C8 File Offset: 0x0003E3C8
	public TIDateTime RescheduleFleetOperation(TISpaceFleetState fleet, OperationData operationData, float daysChange)
	{
		TIDateTime tidateTime = new TIDateTime(operationData.completionDate);
		tidateTime.AddDays(daysChange);
		int num = (int)(daysChange * 24f * 60f * 60f);
		if (tidateTime <= TITimeState.Now())
		{
			tidateTime = TITimeState.Now();
			tidateTime.AddSeconds(1.0);
			num++;
		}
		operationData.Reschedule(tidateTime);
		GameTimeManager.Singleton.ExtendTimeEvent(fleet.fleetOperationCompleteName, fleet, operationData.target, this, num, TITimeQueueRepeatType.Second);
		return tidateTime;
	}

	// Token: 0x06000C54 RID: 3156 RVA: 0x00040248 File Offset: 0x0003E448
	protected bool ActorCanPerformOperation_PassInterruptCheck(TIGameState actorState)
	{
		foreach (OperationData operationData in actorState.ref_fleet.CurrentOperations())
		{
			if (operationData.operation.IsBlockingOperation())
			{
				if (!(operationData.operation as TISpaceFleetOperationTemplate).BreakthroughOps().ConvertAll<IOperation>((Type x) => OperationsManager.operationsLookup[x]).Contains(this))
				{
					return false;
				}
			}
		}
		return true;
	}
}
