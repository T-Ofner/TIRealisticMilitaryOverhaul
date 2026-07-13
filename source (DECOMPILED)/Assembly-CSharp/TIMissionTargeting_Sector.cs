using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000287 RID: 647
public class TIMissionTargeting_Sector : TIMissionTargeting
{
	// Token: 0x060008CB RID: 2251 RVA: 0x00029658 File Offset: 0x00027858
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TISectorState) };
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x00029670 File Offset: 0x00027870
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.AddListener<SectorSelectedEvent>(new EventManager.EventDelegate<SectorSelectedEvent>(this.SectorSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x000296CE File Offset: 0x000278CE
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.RemoveListener<SectorSelectedEvent>(new EventManager.EventDelegate<SectorSelectedEvent>(this.SectorSelectedForTargeting), null);
		}
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x000296F8 File Offset: 0x000278F8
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
			return base.GetDefaultTarget();
		}
		TIMissionState activeMission2 = this.councilor.activeMission;
		if (activeMission2 == null)
		{
			return null;
		}
		return activeMission2.target;
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x0002978A File Offset: 0x0002798A
	private void SectorSelectedForTargeting(SectorSelectedEvent e)
	{
		base.SetTarget(e.sector);
	}
}
