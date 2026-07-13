using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000281 RID: 641
public class TIMissionTargeting_CouncilorHab : TIMissionTargeting
{
	// Token: 0x060008A0 RID: 2208 RVA: 0x0002877A File Offset: 0x0002697A
	public override List<Type> TargetedGameStates()
	{
		return new List<Type>
		{
			typeof(TICouncilorState),
			typeof(TIHabState)
		};
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x000287A4 File Offset: 0x000269A4
	public override void Activate()
	{
		if (!base.activated)
		{
			this.actingCouncilor = this.councilor;
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.AddListener<CouncilorMapItemSelected>(new EventManager.EventDelegate<CouncilorMapItemSelected>(this.CouncilorSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.TriggerEvent(new TargetCouncilors(this.councilor, base.missionTemplate), null, Array.Empty<object>());
		}
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x0002884C File Offset: 0x00026A4C
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.RemoveListener<CouncilorMapItemSelected>(new EventManager.EventDelegate<CouncilorMapItemSelected>(this.CouncilorSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null);
			GameControl.eventManager.TriggerEvent(new DeTargetCouncilors(), null, Array.Empty<object>());
		}
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x000288AC File Offset: 0x00026AAC
	public override TIGameState GetDefaultTarget()
	{
		ICollection<TIGameState> possibleTargets = this.possibleTargets;
		TIMissionState activeMission = this.councilor.activeMission;
		if (possibleTargets.Contains((activeMission != null) ? activeMission.target : null))
		{
			TIMissionState activeMission2 = this.councilor.activeMission;
			if (activeMission2 == null)
			{
				return null;
			}
			return activeMission2.target;
		}
		else
		{
			if (this.councilor.ref_hab != null && this.possibleTargets.Contains(this.councilor.ref_hab))
			{
				return this.councilor.ref_hab;
			}
			if (this.possibleTargets.Contains(GeneralControlsController.UIOtherSelectedState))
			{
				return GeneralControlsController.UIOtherSelectedState;
			}
			if (this.councilor.ref_region != null)
			{
				List<TIGameState> list = this.councilor.ref_region.GetVisibleCouncilorsInRegion(this.councilor.faction).Intersect<TIGameState>(this.possibleTargets).ToList<TIGameState>();
				if (list.Any<TIGameState>())
				{
					return list[0];
				}
				list = this.councilor.ref_nation.GetVisibleCouncilorsInNation(this.councilor.faction).Intersect<TIGameState>(this.possibleTargets).ToList<TIGameState>();
				if (list.Any<TIGameState>())
				{
					return list[0];
				}
			}
			if (this.councilor.ref_hab != null)
			{
				List<TIGameState> list2 = this.councilor.ref_hab.CouncilorsPresentAndKnownToFaction(this.councilor.faction, false, null).Intersect<TIGameState>(this.possibleTargets).ToList<TIGameState>();
				if (list2.Any<TIGameState>())
				{
					return list2[0];
				}
			}
			return base.GetDefaultTarget();
		}
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x00028A25 File Offset: 0x00026C25
	private void HabSelectedForTargeting(HabSelectedEvent e)
	{
		GameControl.eventManager.ClearPendingEvents(e, null, Array.Empty<object>());
		base.SetTarget(e.hab);
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x00028A44 File Offset: 0x00026C44
	private void CouncilorSelectedForTargeting(CouncilorMapItemSelected e)
	{
		if (this.actingCouncilor == e.councilor)
		{
			GameControl.eventManager.ClearPendingEvents(e, null, Array.Empty<object>());
		}
		base.SetTarget(e.councilor);
	}

	// Token: 0x04000622 RID: 1570
	private TICouncilorState actingCouncilor;
}
