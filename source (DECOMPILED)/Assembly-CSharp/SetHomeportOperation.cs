using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000330 RID: 816
public class SetHomeportOperation : TISpaceFleetOperationTemplate
{
	// Token: 0x06000DD8 RID: 3544 RVA: 0x0004618C File Offset: 0x0004438C
	public override bool IsBlockingOperation()
	{
		return false;
	}

	// Token: 0x06000DD9 RID: 3545 RVA: 0x0004618F File Offset: 0x0004438F
	public override bool UpdatePropulsionOnComplete()
	{
		return false;
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x00046192 File Offset: 0x00044392
	public override OperationTiming GetOperationTiming()
	{
		return OperationTiming.InstantExecution;
	}

	// Token: 0x06000DDB RID: 3547 RVA: 0x00046195 File Offset: 0x00044395
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		return true;
	}

	// Token: 0x06000DDC RID: 3548 RVA: 0x00046198 File Offset: 0x00044398
	public override int SortOrder()
	{
		return 25;
	}

	// Token: 0x06000DDD RID: 3549 RVA: 0x0004619C File Offset: 0x0004439C
	public override bool ActorCanPerformOperation(TIGameState actorState, TIGameState target)
	{
		return true;
	}

	// Token: 0x06000DDE RID: 3550 RVA: 0x0004619F File Offset: 0x0004439F
	public override float GetDuration_days(TIGameState actorState, TIGameState target, Trajectory trajectory = null)
	{
		return 0f;
	}

	// Token: 0x06000DDF RID: 3551 RVA: 0x000461A8 File Offset: 0x000443A8
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget = null)
	{
		List<TIGameState> list = actorState.ref_faction.habs.ConvertAll<TIGameState>((TIHabState x) => x.ref_gameState);
		if (actorState.ref_fleet.dockedAtHab && actorState.ref_fleet.dockedLocation.ref_hab.ref_factions.Contains(actorState.ref_faction))
		{
			int num = list.IndexOf(actorState.ref_fleet.ref_hab);
			if (num > -1)
			{
				list.RemoveAt(num);
				list.Insert(0, actorState.ref_fleet.ref_hab);
			}
		}
		else if (actorState.ref_fleet.ref_naturalSpaceObject != null)
		{
			TIGameState tigameState = list.FirstOrDefault<TIGameState>((TIGameState x) => x.ref_naturalSpaceObject == actorState.ref_fleet.ref_naturalSpaceObject);
			if (tigameState != null)
			{
				int num2 = list.IndexOf(tigameState);
				if (num2 > -1)
				{
					list.RemoveAt(num2);
					list.Insert(0, tigameState);
				}
			}
		}
		else if (actorState.ref_fleet.inTransfer)
		{
			TIGameState tigameState2 = list.FirstOrDefault<TIGameState>((TIGameState x) => x.ref_orbit == actorState.ref_fleet.trajectory.originOrbit);
			if (tigameState2 == null)
			{
				tigameState2 = list.FirstOrDefault<TIGameState>((TIGameState x) => x == actorState.ref_fleet.trajectory.destinationStation);
				if (tigameState2 == null)
				{
					tigameState2 = list.FirstOrDefault<TIGameState>((TIGameState x) => x.ref_orbit == actorState.ref_fleet.trajectory.destinationOrbit);
				}
			}
			if (tigameState2 != null)
			{
				int num3 = list.IndexOf(tigameState2);
				if (num3 > -1)
				{
					list.RemoveAt(num3);
					list.Insert(0, tigameState2);
				}
			}
		}
		return list;
	}

	// Token: 0x06000DE0 RID: 3552 RVA: 0x00046360 File Offset: 0x00044560
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_Hab);
	}

	// Token: 0x06000DE1 RID: 3553 RVA: 0x0004636C File Offset: 0x0004456C
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		if (target == null)
		{
			actorState.ref_fleet.SetHomePort(null);
			return;
		}
		actorState.ref_fleet.SetHomePort(target.ref_hab);
	}
}
