using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002F2 RID: 754
public abstract class TIArmyOperationTemplate : TIOperationTemplate
{
	// Token: 0x06000B9E RID: 2974 RVA: 0x0003E738 File Offset: 0x0003C938
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return true;
	}

	// Token: 0x06000B9F RID: 2975 RVA: 0x0003E73B File Offset: 0x0003C93B
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000BA0 RID: 2976 RVA: 0x0003E73E File Offset: 0x0003C93E
	public virtual bool IsCombatOperation()
	{
		return true;
	}

	// Token: 0x06000BA1 RID: 2977 RVA: 0x0003E741 File Offset: 0x0003C941
	public virtual string GetSuccessHeadline(TIArmyState army, TIGameState target)
	{
		return string.Empty;
	}

	// Token: 0x06000BA2 RID: 2978 RVA: 0x0003E748 File Offset: 0x0003C948
	public virtual string GetFailureHeadline(TIArmyState army, TIGameState target)
	{
		return string.Empty;
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x0003E74F File Offset: 0x0003C94F
	public virtual string GetSuccessSummary(TIArmyState army, TIGameState target)
	{
		return string.Empty;
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x0003E756 File Offset: 0x0003C956
	public virtual string GetSuccessDetail(TIArmyState army, TIGameState target)
	{
		return string.Empty;
	}

	// Token: 0x06000BA5 RID: 2981 RVA: 0x0003E75D File Offset: 0x0003C95D
	public virtual string GetFailureSummary(TIArmyState army, TIGameState target)
	{
		return string.Empty;
	}

	// Token: 0x06000BA6 RID: 2982 RVA: 0x0003E764 File Offset: 0x0003C964
	public virtual string GetFailureDetail(TIArmyState army, TIGameState target)
	{
		return string.Empty;
	}

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x0003E76B File Offset: 0x0003C96B
	public virtual bool isConvenienceOperation
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000BA8 RID: 2984 RVA: 0x0003E770 File Offset: 0x0003C970
	public override bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate)
	{
		if (actor.isArmyState)
		{
			TIArmyState ref_army = actor.ref_army;
			if (ref_army.currentOperations.Count > 0)
			{
				ref_army.ClearOperations();
			}
			if (this is DeployArmyOperation)
			{
				if (target == ref_army.currentRegion)
				{
					ref_army.SetArmyDataDirty();
					return true;
				}
				bool flag = ref_army.homeNation.wars.Contains(target.ref_region.ref_nation);
				if (!ref_army.currentRegion.AdjacentRegions(flag).Contains(target.ref_region))
				{
					ref_army.SetSeaTransitStages(TITimeState.Now(), opCompleteDate, target.ref_region);
				}
			}
			ref_army.currentOperations.Add(new OperationData(this, target, TITimeState.Now(), opCompleteDate));
			string armyOperationCompleteEventName = ref_army.armyOperationCompleteEventName;
			TITimeEvent.CreateNewTimeEvent(opCompleteDate, ref_army, target, this, armyOperationCompleteEventName, true, false, TITimeQueueRepeatType.None, 1, true, false);
			GameControl.eventManager.TriggerEvent(new StartArmyOperation(actor, this, target), null, (from x in new object[] { actor, target }.Distinct<object>()
				where x != null
				select x).ToArray<object>());
			ref_army.SetArmyDataDirty();
			return true;
		}
		return false;
	}
}
