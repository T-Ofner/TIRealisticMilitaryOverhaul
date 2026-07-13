using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000280 RID: 640
public class TIMissionTargeting_Hab : TIMissionTargeting
{
	// Token: 0x0600089A RID: 2202 RVA: 0x000286A1 File Offset: 0x000268A1
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TIHabState) };
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x000286B8 File Offset: 0x000268B8
	public override void Activate()
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			this.possibleTargets = base.missionTemplate.target.GetValidTargets(base.missionTemplate, this.councilor);
			base.SetDefaultTarget();
			GameControl.eventManager.AddListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null, null, true, false);
		}
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x00028716 File Offset: 0x00026916
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.RemoveListener<HabSelectedEvent>(new EventManager.EventDelegate<HabSelectedEvent>(this.HabSelectedForTargeting), null);
		}
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x0002873D File Offset: 0x0002693D
	public override TIGameState GetDefaultTarget()
	{
		if (this.councilor.ref_hab != null)
		{
			return this.councilor.ref_hab;
		}
		return base.GetDefaultTarget();
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x00028764 File Offset: 0x00026964
	private void HabSelectedForTargeting(HabSelectedEvent e)
	{
		base.SetTarget(e.hab);
	}
}
