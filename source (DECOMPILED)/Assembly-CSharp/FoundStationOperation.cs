using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200033F RID: 831
public abstract class FoundStationOperation : FoundHabOperation
{
	// Token: 0x06000E71 RID: 3697 RVA: 0x00048790 File Offset: 0x00046990
	public override bool OpVisibleToActor(TIGameState actorState, TIGameState targetState = null)
	{
		TINaturalSpaceObjectState ref_naturalSpaceObject = targetState.ref_naturalSpaceObject;
		if (ref_naturalSpaceObject != null && ref_naturalSpaceObject.orbits != null && ref_naturalSpaceObject.orbits.Count > 0 && TIEffectsState.CheckForAnyEffectInContext(this.GetRequiredConstructionTechEffectContext(), actorState))
		{
			TIFactionState faction = actorState.ref_faction;
			return ref_naturalSpaceObject.orbits.Any<TIOrbitState>((TIOrbitState x) => x.NewStationAllowed(this.GetTier(), null) && faction.EligibleforColonization(x));
		}
		return false;
	}

	// Token: 0x06000E72 RID: 3698 RVA: 0x00048804 File Offset: 0x00046A04
	public override List<TIGameState> GetPossibleTargets(TIGameState actorState, TIGameState defaultTarget)
	{
		List<TIOrbitState> orbits = defaultTarget.ref_naturalSpaceObject.orbits;
		List<TIGameState> list;
		if (orbits == null)
		{
			list = null;
		}
		else
		{
			IEnumerable<TIOrbitState> enumerable = orbits.Where<TIOrbitState>((TIOrbitState x) => x.NewStationAllowed(this.GetTier(), null));
			if (enumerable == null)
			{
				list = null;
			}
			else
			{
				list = enumerable.ToList<TIOrbitState>().ConvertAll<TIGameState>((TIOrbitState x) => x);
			}
		}
		return list ?? new List<TIGameState>();
	}

	// Token: 0x06000E73 RID: 3699 RVA: 0x0004886D File Offset: 0x00046A6D
	public override Type GetTargetingMethod()
	{
		return typeof(TIOperationTargeting_OrbitMany);
	}

	// Token: 0x06000E74 RID: 3700 RVA: 0x00048879 File Offset: 0x00046A79
	public override bool OnOperationConfirm(TIGameState actorState, TIGameState target, TIResourcesCost resourcesCost, Trajectory trajectory = null)
	{
		if (resourcesCost == null)
		{
			Log.Error("Null resources cost passed to FoundStationOperation.OnOperationConfirm", Array.Empty<object>());
			return false;
		}
		this.deliveryDuration_days = resourcesCost.completionTime_days;
		if (base.OnOperationConfirm(actorState, target, resourcesCost, trajectory))
		{
			target.ref_orbit.MarkPendingHab();
			return true;
		}
		return false;
	}

	// Token: 0x06000E75 RID: 3701 RVA: 0x000488B6 File Offset: 0x00046AB6
	public override void ExecuteOperation(TIGameState actorState, TIGameState target)
	{
		target.ref_orbit.FoundHab();
		base.FoundHab(actorState.ref_faction, target.ref_orbit, this.GetTier());
	}
}
