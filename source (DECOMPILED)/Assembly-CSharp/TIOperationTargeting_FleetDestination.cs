using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002E9 RID: 745
public class TIOperationTargeting_FleetDestination : TIOperationTargeting
{
	// Token: 0x06000B3A RID: 2874 RVA: 0x0003D197 File Offset: 0x0003B397
	public override List<Type> TargetedGameStates()
	{
		return new List<Type>
		{
			typeof(TIHabState),
			typeof(TISpaceFleetState),
			typeof(TIOrbitState)
		};
	}

	// Token: 0x06000B3B RID: 2875 RVA: 0x0003D1CE File Offset: 0x0003B3CE
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.Transfer;
	}

	// Token: 0x06000B3C RID: 2876 RVA: 0x0003D1D1 File Offset: 0x0003B3D1
	public override void Init(IOperation operationType, TIGameState actorState, TIGameState defaultTarget = null)
	{
		this.operationType = operationType;
		this.actorState = actorState;
		this.fleet = actorState as TISpaceFleetState;
		this.faction = this.fleet.faction;
		this.possibleTargets = operationType.GetPossibleTargets(actorState, defaultTarget);
	}

	// Token: 0x06000B3D RID: 2877 RVA: 0x0003D20C File Offset: 0x0003B40C
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			base.SetDefaultTarget(forceTarget);
			GameControl.eventManager.TriggerEvent(new FleetTargetDestination(this.fleet), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelectedForDestinationTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForDestinationTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<SpaceBodySelectedEvent>(new EventManager.EventDelegate<SpaceBodySelectedEvent>(this.SpaceBodySelectedForDestinationTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<LagrangePointSelectedEvent>(new EventManager.EventDelegate<LagrangePointSelectedEvent>(this.LagrangePointSelectedForDestinationTargeting), null, null, true, false);
		}
	}

	// Token: 0x06000B3E RID: 2878 RVA: 0x0003D2B8 File Offset: 0x0003B4B8
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetFleetDestinations(), null, Array.Empty<object>());
			GameControl.eventManager.TriggerEvent(new DeTargetOrbits(this.faction), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelectedForDestinationTargeting), null);
			GameControl.eventManager.RemoveListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForDestinationTargeting), null);
			GameControl.eventManager.RemoveListener<SpaceBodySelectedEvent>(new EventManager.EventDelegate<SpaceBodySelectedEvent>(this.SpaceBodySelectedForDestinationTargeting), null);
			GameControl.eventManager.RemoveListener<LagrangePointSelectedEvent>(new EventManager.EventDelegate<LagrangePointSelectedEvent>(this.LagrangePointSelectedForDestinationTargeting), null);
			GameControl.eventManager.RemoveListener<OrbitSelectedEvent>(new EventManager.EventDelegate<OrbitSelectedEvent>(this.OrbitSelectedForTargeting), null);
		}
	}

	// Token: 0x06000B3F RID: 2879 RVA: 0x0003D379 File Offset: 0x0003B579
	private void FleetSelectedForDestinationTargeting(FleetSelectedEvent e)
	{
		base.AttemptSetTarget(e.fleet);
	}

	// Token: 0x06000B40 RID: 2880 RVA: 0x0003D387 File Offset: 0x0003B587
	private void HabSelectedForDestinationTargeting(HabSelectedEvent e)
	{
		base.AttemptSetTarget(e.hab);
	}

	// Token: 0x06000B41 RID: 2881 RVA: 0x0003D398 File Offset: 0x0003B598
	private void SpaceBodySelectedForDestinationTargeting(SpaceBodySelectedEvent e)
	{
		List<TIGameState> list = this.possibleTargets.Intersect<TIGameState>(e.spaceBody.orbits).ToList<TIGameState>();
		if (list.Count >= 1)
		{
			this.currentTarget = list[0];
			GameControl.eventManager.TriggerEvent(new OperationTargettedEvent(this.currentTarget, this.actorState), null, Array.Empty<object>());
			if (list.Count > 1)
			{
				GameControl.eventManager.TriggerEvent(new TargetOrbits(this.actorState, e.spaceBody), null, Array.Empty<object>());
				GameControl.eventManager.AddListener<OrbitSelectedEvent>(new EventManager.EventDelegate<OrbitSelectedEvent>(this.OrbitSelectedForTargeting), null, null, true, false);
			}
		}
	}

	// Token: 0x06000B42 RID: 2882 RVA: 0x0003D43C File Offset: 0x0003B63C
	private void LagrangePointSelectedForDestinationTargeting(LagrangePointSelectedEvent e)
	{
		List<TIGameState> list = this.possibleTargets.Intersect<TIGameState>(e.lagrangePoint.orbits).ToList<TIGameState>();
		if (list.Count >= 1)
		{
			this.currentTarget = list[0];
			GameControl.eventManager.TriggerEvent(new OperationTargettedEvent(this.currentTarget, this.actorState), null, Array.Empty<object>());
			if (list.Count > 1)
			{
				GameControl.eventManager.TriggerEvent(new TargetOrbits(this.actorState, e.lagrangePoint), null, Array.Empty<object>());
				GameControl.eventManager.AddListener<OrbitSelectedEvent>(new EventManager.EventDelegate<OrbitSelectedEvent>(this.OrbitSelectedForTargeting), null, null, true, false);
			}
		}
	}

	// Token: 0x06000B43 RID: 2883 RVA: 0x0003D4E0 File Offset: 0x0003B6E0
	private void OrbitSelectedForTargeting(OrbitSelectedEvent e)
	{
		base.AttemptSetTarget(e.orbit);
	}

	// Token: 0x06000B44 RID: 2884 RVA: 0x0003D4F0 File Offset: 0x0003B6F0
	public override TIGameState GetDefaultTarget()
	{
		if (this.possibleTargets.Contains(GeneralControlsController.UIOtherSelectedState))
		{
			return GeneralControlsController.UIOtherSelectedState;
		}
		TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
		if (uiotherSelectedState != null && uiotherSelectedState.isNaturalSpaceObjectState && GeneralControlsController.UIOtherSelectedState.ref_naturalSpaceObject.orbits.Count > 0)
		{
			TIOrbitState tiorbitState = GeneralControlsController.UIOtherSelectedState.ref_naturalSpaceObject.orbits.FirstOrDefault<TIOrbitState>((TIOrbitState x) => x != this.fleet.orbitState);
			if (tiorbitState != null && this.possibleTargets.Contains(tiorbitState))
			{
				return tiorbitState;
			}
		}
		if (this.fleet.homeport != null && !this.fleet.homeport.deleted && this.fleet.dockedLocation != this.fleet.homeport)
		{
			if (this.fleet.homeport.IsBase)
			{
				TIOrbitState tiorbitState2 = this.fleet.homeport.ref_naturalSpaceObject.orbits.FirstOrDefault<TIOrbitState>((TIOrbitState x) => x.interfaceOrbit);
				if (tiorbitState2 != null && this.possibleTargets.Contains(tiorbitState2))
				{
					return tiorbitState2;
				}
			}
			else if (this.possibleTargets.Contains(this.fleet.homeport))
			{
				return this.fleet.homeport;
			}
		}
		TINaturalSpaceObjectState tinaturalSpaceObjectState = ((this.fleet.orbitState != null) ? this.fleet.orbitState.barycenter : this.fleet.trajectory.GetBarycenterAtTime(TITimeState.Now()));
		if (tinaturalSpaceObjectState.orbits.Count > 1)
		{
			using (List<TIOrbitState>.Enumerator enumerator = tinaturalSpaceObjectState.orbits.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIOrbitState tiorbitState3 = enumerator.Current;
					if (this.fleet.orbitState != tiorbitState3 && this.possibleTargets.Contains(tiorbitState3))
					{
						return tiorbitState3;
					}
				}
				goto IL_0280;
			}
		}
		TINaturalSpaceObjectState barycenter = tinaturalSpaceObjectState.barycenter;
		if (barycenter != null && barycenter.orbits.Count > 0)
		{
			using (List<TIOrbitState>.Enumerator enumerator = tinaturalSpaceObjectState.barycenter.orbits.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TIOrbitState tiorbitState4 = enumerator.Current;
					if (this.possibleTargets.Contains(tiorbitState4))
					{
						return tiorbitState4;
					}
				}
				goto IL_0280;
			}
		}
		if (this.possibleTargets.Contains(GameStateManager.LEOStates().First<TIOrbitState>()))
		{
			return GameStateManager.LEOStates().First<TIOrbitState>();
		}
		IL_0280:
		return this.possibleTargets[0];
	}

	// Token: 0x04000E43 RID: 3651
	private TISpaceFleetState fleet;

	// Token: 0x04000E44 RID: 3652
	private TIFactionState faction;
}
