using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Systems.GameTime;

// Token: 0x020002F4 RID: 756
public abstract class DeployArmyOperation : TIArmyOperationTemplate
{
	// Token: 0x17000178 RID: 376
	// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x0003E960 File Offset: 0x0003CB60
	// (set) Token: 0x06000BB5 RID: 2997 RVA: 0x0003E968 File Offset: 0x0003CB68
	public bool JourneyMode { get; protected set; }

	// Token: 0x06000BB6 RID: 2998 RVA: 0x0003E971 File Offset: 0x0003CB71
	public void SetJourneyMode(bool allowJournies)
	{
		this.JourneyMode = allowJournies;
	}

	// Token: 0x06000BB7 RID: 2999 RVA: 0x0003E97A File Offset: 0x0003CB7A
	public DeployArmyOperation(bool allowJournies_ = false)
	{
		this.JourneyMode = allowJournies_;
	}

	// Token: 0x06000BB8 RID: 3000 RVA: 0x0003E989 File Offset: 0x0003CB89
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.DelayedExecutionOfInstantEffect;
	}

	// Token: 0x06000BB9 RID: 3001 RVA: 0x0003E98C File Offset: 0x0003CB8C
	public override int SortOrder()
	{
		return 0;
	}

	// Token: 0x06000BBA RID: 3002 RVA: 0x0003E98F File Offset: 0x0003CB8F
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Region);
	}

	// Token: 0x06000BBB RID: 3003 RVA: 0x0003E99B File Offset: 0x0003CB9B
	public override bool IsCombatOperation()
	{
		return false;
	}

	// Token: 0x06000BBC RID: 3004 RVA: 0x0003E9A0 File Offset: 0x0003CBA0
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		TIArmyState ref_army = actorState.ref_army;
		if (this.JourneyMode)
		{
			float num;
			ref_army.GetJourney(ref_army.currentRegion, target.ref_region, out num);
			return num;
		}
		return actorState.ref_army.GetDeploymentToAdjacentRegionDuration_Days(target.ref_region);
	}

	// Token: 0x06000BBD RID: 3005 RVA: 0x0003E9E4 File Offset: 0x0003CBE4
	public override bool OnOperationConfirm(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost = null, Trajectory trajectory = null)
	{
		TIArmyState ref_army = actorState.ref_army;
		TIRegionState ref_region = target.ref_region;
		if (this.JourneyMode && ref_army.currentRegion != ref_region)
		{
			float num;
			List<TIRegionState> journey = ref_army.GetJourney(ref_army.currentRegion, ref_region, out num);
			if (journey == null)
			{
				return false;
			}
			target = journey[1];
			if (ref_army.destinationQueue.Count == 0)
			{
				ref_army.destinationQueue.Add(ref_region);
			}
		}
		GameControl.eventManager.TriggerEvent(new ArmyPathChanged(ref_army), null, new object[] { ref_army.currentRegion });
		List<TIRegionState> list = ref_army.destinationQueue.ToList<TIRegionState>();
		bool flag = base.OnOperationConfirm(actorState, target, resourcesCost, trajectory);
		ref_army.destinationQueue = list;
		if (flag && ref_region != ref_army.currentRegion)
		{
			ref_army.SetIsMoving();
			if (ref_army.homeNation.wars.Contains(ref_region.nation) || (ref_army.AlienMegafaunaArmy && !ref_region.nation.alienNation))
			{
				TINotificationQueueState.LogArmyLaunchesTowardEnemyRegion(ref_army, ref_region);
			}
		}
		return flag;
	}

	// Token: 0x06000BBE RID: 3006 RVA: 0x0003EAD8 File Offset: 0x0003CCD8
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		TIArmyState ref_army = actorState.ref_army;
		TIRegionState ref_region = target.ref_region;
		if (ref_army.currentRegion == target)
		{
			ref_army.currentOperations.RemoveAt(0);
			ref_army.SetNotMoving();
			return;
		}
		ref_army.MoveArmyToRegion(ref_region, false);
		if (ref_army.destinationQueue.Count > 0)
		{
			if (ref_army.destinationQueue.First<TIRegionState>() == ref_army.currentRegion)
			{
				ref_army.destinationQueue.RemoveAt(0);
			}
			if (ref_army.destinationQueue.Count > 0)
			{
				if (ref_army.ref_faction != null)
				{
					ref_army.ref_faction.playerControl.StartAction(new ConfirmOperationAction(actorState, ref_army.destinationQueue.First<TIRegionState>(), new DeployArmyOperation_OpenTarget(true), null, null));
				}
				else
				{
					new DeployArmyOperation_OpenTarget(false).OnOperationConfirm(ref_army, ref_army.destinationQueue.First<TIRegionState>(), null, null);
				}
			}
		}
		if (ref_army.destinationQueue.Count == 0 || !ref_army.InFriendlyRegion)
		{
			TINotificationQueueState.LogArmyArrivesInRegion(ref_army, ref_army.currentRegion);
		}
	}

	// Token: 0x06000BBF RID: 3007 RVA: 0x0003EBD4 File Offset: 0x0003CDD4
	public override void OnOperationCancel(TIGameState actorState, TIGameState target, TIDateTime opCompleteDate)
	{
		base.OnOperationCancel(actorState, target, opCompleteDate);
		if (!actorState.isArmyState)
		{
			return;
		}
		TIArmyState ref_army = actorState.ref_army;
		ref_army.destinationQueue.Clear();
		GameTimeManager.Singleton.CancelTimeEvent(ref_army.armyOperationCompleteEventName, ref_army, target, this, opCompleteDate);
	}

	// Token: 0x06000BC0 RID: 3008 RVA: 0x0003EC19 File Offset: 0x0003CE19
	public override bool Equals(object obj)
	{
		return obj is DeployArmyOperation;
	}
}
