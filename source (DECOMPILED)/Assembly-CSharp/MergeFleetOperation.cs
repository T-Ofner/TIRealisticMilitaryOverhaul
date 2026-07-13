using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200031B RID: 795
public class MergeFleetOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000CE8 RID: 3304 RVA: 0x00041642 File Offset: 0x0003F842
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000CE9 RID: 3305 RVA: 0x00041645 File Offset: 0x0003F845
	public override int SortOrder()
	{
		return 6;
	}

	// Token: 0x06000CEA RID: 3306 RVA: 0x00041648 File Offset: 0x0003F848
	public override bool UpdatePropulsionOnComplete()
	{
		return false;
	}

	// Token: 0x06000CEB RID: 3307 RVA: 0x0004164B File Offset: 0x0003F84B
	public override bool IsBlockingOperation()
	{
		return true;
	}

	// Token: 0x06000CEC RID: 3308 RVA: 0x0004164E File Offset: 0x0003F84E
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return true;
	}

	// Token: 0x06000CED RID: 3309 RVA: 0x00041654 File Offset: 0x0003F854
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		if (base.ActorCanPerformOperation_PassInterruptCheck(actorState) && !ref_fleet.inCombatOrWaitingForCombat)
		{
			foreach (TISpaceFleetState tispaceFleetState in ref_fleet.faction.fleets)
			{
				if (ref_fleet.CanMerge(tispaceFleetState))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x06000CEE RID: 3310 RVA: 0x000416D0 File Offset: 0x0003F8D0
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return -1f;
	}

	// Token: 0x06000CEF RID: 3311 RVA: 0x000416D8 File Offset: 0x0003F8D8
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		TISpaceFleetState ref_fleet = actorState.ref_fleet;
		List<TIGameState> list = new List<TIGameState>();
		foreach (TISpaceFleetState tispaceFleetState in ref_fleet.faction.fleets)
		{
			if (ref_fleet.CanMerge(tispaceFleetState))
			{
				list.Add(tispaceFleetState);
			}
		}
		return list;
	}

	// Token: 0x06000CF0 RID: 3312 RVA: 0x00041748 File Offset: 0x0003F948
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Fleet);
	}

	// Token: 0x06000CF1 RID: 3313 RVA: 0x00041754 File Offset: 0x0003F954
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		bool flag = false;
		FactionGoal_Fleet factionGoal_Fleet = actorState.ref_fleet.AssignedGoal();
		if (factionGoal_Fleet != null && factionGoal_Fleet is FactionGoal_JoinFleet && factionGoal_Fleet.target().ref_fleet == target.ref_fleet)
		{
			flag = true;
		}
		TISpaceFleetState tispaceFleetState = (flag ? target.ref_fleet : actorState.ref_fleet);
		TISpaceFleetState tispaceFleetState2 = (flag ? actorState.ref_fleet : target.ref_fleet);
		List<TISpaceFleetState> fleetsToIgnore = tispaceFleetState2.CheckForTransferTargetLoop();
		foreach (Trajectory trajectory in from x in GameStateManager.IterateByClass<TISpaceFleetState>(false)
			where x.transferAssigned && !fleetsToIgnore.Contains(x)
			select x.trajectory)
		{
			int num = 100;
			while (trajectory != null && num > 0)
			{
				num--;
				if (trajectory.destinationFleet == tispaceFleetState2)
				{
					if ((TIGameState)trajectory.fleet != tispaceFleetState.ref_gameState)
					{
						trajectory.ChangeDestinationFleet(tispaceFleetState);
					}
					else
					{
						trajectory.DestinationDestroyed();
					}
				}
				trajectory = trajectory.nextTrajectory;
			}
		}
		string displayName = tispaceFleetState2.GetDisplayName(GameControl.control.activePlayer);
		List<TISpaceShipState> list = new List<TISpaceShipState>(tispaceFleetState2.ships);
		if (tispaceFleetState2.dockedAtHab)
		{
			tispaceFleetState2.DepartFromDockingLocation();
		}
		tispaceFleetState.AddShipsToFleet(list, tispaceFleetState2, false, false);
		TINotificationQueueState.LogFleetsMerged(tispaceFleetState, displayName);
		tispaceFleetState.AddFleetLog("MergedInto");
	}
}
