using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002F1 RID: 753
public abstract class TIOperationTemplate : TIDataTemplate, IOperation
{
	// Token: 0x06000B81 RID: 2945 RVA: 0x0003E491 File Offset: 0x0003C691
	public string GetDisplayName()
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".displayName").ToString());
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x0003E4B7 File Offset: 0x0003C6B7
	public virtual string GetDescription(TIGameState actorState = null, TIGameState target = null)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString());
	}

	// Token: 0x06000B83 RID: 2947
	public abstract int SortOrder();

	// Token: 0x06000B84 RID: 2948 RVA: 0x0003E4DD File Offset: 0x0003C6DD
	public virtual bool IsBlockingOperation()
	{
		return false;
	}

	// Token: 0x06000B85 RID: 2949 RVA: 0x0003E4E0 File Offset: 0x0003C6E0
	public virtual bool RequiresThrustProfile()
	{
		return false;
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x0003E4E3 File Offset: 0x0003C6E3
	public virtual bool HasResourceCost()
	{
		return false;
	}

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x06000B87 RID: 2951 RVA: 0x0003E4E6 File Offset: 0x0003C6E6
	public string operationIconImagePath
	{
		get
		{
			return new StringBuilder("operations/ICO_").Append(base.GetType().Name).ToString();
		}
	}

	// Token: 0x06000B88 RID: 2952 RVA: 0x0003E507 File Offset: 0x0003C707
	public string GetOperationIconImagePath_On()
	{
		return new StringBuilder(this.operationIconImagePath).Append("_on").ToString();
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x0003E523 File Offset: 0x0003C723
	public string GetOperationIconImagePath_Off()
	{
		return new StringBuilder(this.operationIconImagePath).Append("_off").ToString();
	}

	// Token: 0x06000B8A RID: 2954
	public abstract bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null);

	// Token: 0x06000B8B RID: 2955 RVA: 0x0003E53F File Offset: 0x0003C73F
	public virtual bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return this.GetPossibleTargets(actorState, null).Count > 0;
	}

	// Token: 0x06000B8C RID: 2956
	public abstract List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null);

	// Token: 0x06000B8D RID: 2957
	public abstract Type GetTargetingMethod();

	// Token: 0x06000B8E RID: 2958
	public abstract float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null);

	// Token: 0x06000B8F RID: 2959 RVA: 0x0003E551 File Offset: 0x0003C751
	public virtual bool UseResourceCostDuration()
	{
		return false;
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x0003E554 File Offset: 0x0003C754
	public virtual bool UseAbsoluteCompletionDateFromTrajectory()
	{
		return false;
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x0003E557 File Offset: 0x0003C757
	public TIOperationTemplate GetTemplate()
	{
		return this;
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x0003E55A File Offset: 0x0003C75A
	public virtual List<TIResourcesCost> ResourceCostOptions(TIFactionState faction, TIGameState target, TIGameState actor, bool checkCanAfford = true)
	{
		return null;
	}

	// Token: 0x06000B93 RID: 2963
	public abstract bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate);

	// Token: 0x06000B94 RID: 2964
	public abstract OperationTiming GetOperationTiming();

	// Token: 0x06000B95 RID: 2965 RVA: 0x0003E55D File Offset: 0x0003C75D
	public virtual bool Repeatable()
	{
		return false;
	}

	// Token: 0x06000B96 RID: 2966 RVA: 0x0003E560 File Offset: 0x0003C760
	public virtual bool WarnTarget(TIGameState target)
	{
		return false;
	}

	// Token: 0x06000B97 RID: 2967 RVA: 0x0003E563 File Offset: 0x0003C763
	public TIOperationTemplate()
	{
		base.dataName = base.GetType().ToString();
		this._displayName = this.GetDisplayName();
		TemplateManager.Add(this, typeof(TIOperationTemplate), false);
	}

	// Token: 0x06000B98 RID: 2968 RVA: 0x0003E59C File Offset: 0x0003C79C
	public bool ValidOperation(TIGameState actorState, TIGameState target, TIResourcesCost cost = null)
	{
		List<TIGameState> possibleTargets = this.GetPossibleTargets(actorState, target);
		return possibleTargets.Count > 0 && possibleTargets.Contains(target) && (cost == null || cost.CanAfford(actorState.ref_faction, 1f, null, float.PositiveInfinity));
	}

	// Token: 0x06000B99 RID: 2969 RVA: 0x0003E5E4 File Offset: 0x0003C7E4
	protected bool OnOperationConfirm_Base(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost = null, Trajectory trajectory = null)
	{
		if (!this.ValidOperation(actorState, target, resourcesCost))
		{
			return false;
		}
		TIDateTime tidateTime = TITimeState.Now();
		float duration_days = this.GetDuration_days(actorState, target, trajectory);
		if ((resourcesCost == null || !this.UseResourceCostDuration()) && duration_days > 0f)
		{
			tidateTime.AddDays(duration_days);
		}
		if (resourcesCost != null)
		{
			if (this.UseResourceCostDuration() && resourcesCost.completionTime_days > 0f)
			{
				tidateTime.AddDays(resourcesCost.completionTime_days);
			}
			resourcesCost.PayCost(actorState.ref_faction, base.GetType().ToString());
		}
		if (this.UseAbsoluteCompletionDateFromTrajectory() && trajectory != null)
		{
			tidateTime = trajectory.launchTime;
			if (tidateTime < TITimeState.Now())
			{
				this.OnOperationExecute(actorState, target);
				return true;
			}
		}
		if (this.GetOperationTiming() == OperationTiming.InstantExecution)
		{
			this.OnOperationExecute(actorState, target);
			return true;
		}
		return this.OperationConfirmed(actorState, target, tidateTime);
	}

	// Token: 0x06000B9A RID: 2970 RVA: 0x0003E6AA File Offset: 0x0003C8AA
	public virtual bool OnOperationConfirm(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost = null, Trajectory trajectory = null)
	{
		return this.OnOperationConfirm_Base(actorState, target, resourcesCost, trajectory);
	}

	// Token: 0x06000B9B RID: 2971
	public abstract void ExecuteOperation(TIGameState actorState, TIGameState target);

	// Token: 0x06000B9C RID: 2972 RVA: 0x0003E6B8 File Offset: 0x0003C8B8
	public void OnOperationExecute(TIGameState actorState, TIGameState target)
	{
		if (TIGameState.Valid(actorState))
		{
			this.ExecuteOperation(actorState, target);
			GameControl.eventManager.TriggerEvent(new OperationExecuted(actorState, this, target), null, (from x in new object[] { actorState, target }.Distinct<object>()
				where x != null
				select x).ToArray<object>());
			TIFactionState ref_faction = actorState.ref_faction;
			if (ref_faction == null)
			{
				return;
			}
			ref_faction.CheckForMilestonesCompleteViaOperation(this, target);
		}
	}

	// Token: 0x06000B9D RID: 2973 RVA: 0x0003E736 File Offset: 0x0003C936
	public virtual void OnOperationCancel(TIGameState actorState, TIGameState target, TIDateTime opCompleteDate)
	{
	}
}
