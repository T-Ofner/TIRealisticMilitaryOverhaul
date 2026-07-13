using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000283 RID: 643
public class TIMissionTargeting_Org : TIMissionTargeting
{
	// Token: 0x060008AF RID: 2223 RVA: 0x00028E64 File Offset: 0x00027064
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIOrgState) };
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x00028E7C File Offset: 0x0002707C
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			EventManager eventManager = GameControl.eventManager;
			TICouncilorState councilor = this.councilor;
			TIMissionTemplate missionTemplate = base.missionTemplate;
			IList<TIGameState> possibleTargets = this.possibleTargets;
			TIGameState currentTarget = this.currentTarget;
			eventManager.TriggerEvent(new TargetOrgs(councilor, missionTemplate, possibleTargets, (currentTarget != null) ? currentTarget.ref_org : null), null, Array.Empty<object>());
			GameControl.eventManager.AddListener<OrgSelectedEvent>(new EventManager.EventDelegate<OrgSelectedEvent>(this.OrgSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x00028F16 File Offset: 0x00027116
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DeTargetOrgs(), null, Array.Empty<object>());
			GameControl.eventManager.RemoveListener<OrgSelectedEvent>(new EventManager.EventDelegate<OrgSelectedEvent>(this.OrgSelectedForTargeting), null);
		}
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x00028F52 File Offset: 0x00027152
	public void OrgSelectedForTargeting(OrgSelectedEvent e)
	{
		base.SetTarget(e.org);
	}
}
