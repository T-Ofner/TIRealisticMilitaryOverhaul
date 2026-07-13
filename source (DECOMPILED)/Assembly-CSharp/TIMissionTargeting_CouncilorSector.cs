using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000288 RID: 648
public class TIMissionTargeting_CouncilorSector : TIMissionTargeting
{
	// Token: 0x060008D1 RID: 2257 RVA: 0x000297A0 File Offset: 0x000279A0
	public override List<Type> TargetedGameStates()
	{
		return new List<Type>
		{
			typeof(TICouncilorState),
			typeof(TISectorState)
		};
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x000297C8 File Offset: 0x000279C8
	public override void Activate()
	{
		if (!base.activated)
		{
			this.actingCouncilor = this.councilor;
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.AddListener<CouncilorMapItemSelected>(new EventManager.EventDelegate<CouncilorMapItemSelected>(this.CouncilorSelectedForTargeting), null, null, true, false);
			GameControl.eventManager.AddListener<SectorSelectedEvent>(new EventManager.EventDelegate<SectorSelectedEvent>(this.SectorSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x0002984C File Offset: 0x00027A4C
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.RemoveListener<CouncilorMapItemSelected>(new EventManager.EventDelegate<CouncilorMapItemSelected>(this.CouncilorSelectedForTargeting), null);
			GameControl.eventManager.RemoveListener<SectorSelectedEvent>(new EventManager.EventDelegate<SectorSelectedEvent>(this.SectorSelectedForTargeting), null);
		}
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x0002988C File Offset: 0x00027A8C
	public override TIGameState GetDefaultTarget()
	{
		ICollection<TIGameState> possibleTargets = this.possibleTargets;
		TIMissionState activeMission = this.councilor.activeMission;
		if (!possibleTargets.Contains((activeMission != null) ? activeMission.target : null))
		{
			if (this.councilor.ref_hab != null)
			{
				List<TIGameState> list = this.councilor.ref_hab.sectors.Intersect<TIGameState>(this.possibleTargets).ToList<TIGameState>();
				if (list.Any<TIGameState>())
				{
					return list[0];
				}
			}
			else if (this.councilor.ref_region != null)
			{
				List<TIGameState> list2 = this.councilor.ref_region.GetVisibleCouncilorsInRegion(this.councilor.faction).Intersect<TIGameState>(this.possibleTargets).ToList<TIGameState>();
				if (list2.Any<TIGameState>())
				{
					return list2[0];
				}
				list2 = this.councilor.ref_nation.GetVisibleCouncilorsInNation(this.councilor.faction).Intersect<TIGameState>(this.possibleTargets).ToList<TIGameState>();
				if (list2.Any<TIGameState>())
				{
					return list2[0];
				}
				list2 = this.councilor.ref_hab.CouncilorsPresentAndKnownToFaction(this.councilor.faction, false, null).Intersect<TIGameState>(this.possibleTargets).ToList<TIGameState>();
				if (list2.Any<TIGameState>())
				{
					return list2[0];
				}
			}
			return base.GetDefaultTarget();
		}
		TIMissionState activeMission2 = this.councilor.activeMission;
		if (activeMission2 == null)
		{
			return null;
		}
		return activeMission2.target;
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x000299ED File Offset: 0x00027BED
	private void SectorSelectedForTargeting(SectorSelectedEvent e)
	{
		base.SetTarget(e.sector);
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x000299FB File Offset: 0x00027BFB
	private void CouncilorSelectedForTargeting(CouncilorMapItemSelected e)
	{
		if (this.actingCouncilor == e.councilor)
		{
			GameControl.eventManager.ClearPendingEvents(e, null, Array.Empty<object>());
		}
		base.SetTarget(e.councilor);
	}

	// Token: 0x04000624 RID: 1572
	private TICouncilorState actingCouncilor;
}
