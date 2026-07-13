using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Audio;

// Token: 0x02000274 RID: 628
public abstract class TIMissionTargeting : TITargeting
{
	// Token: 0x17000104 RID: 260
	// (get) Token: 0x06000849 RID: 2121 RVA: 0x00026D87 File Offset: 0x00024F87
	// (set) Token: 0x0600084A RID: 2122 RVA: 0x00026D8F File Offset: 0x00024F8F
	public TIMissionTemplate missionTemplate { get; protected set; }

	// Token: 0x0600084B RID: 2123 RVA: 0x00026D98 File Offset: 0x00024F98
	public virtual TIGameState GetDefaultTarget()
	{
		if (this.possibleTargets.Count > 0)
		{
			return this.possibleTargets[0];
		}
		return null;
	}

	// Token: 0x0600084C RID: 2124
	public abstract void Activate();

	// Token: 0x0600084D RID: 2125
	public abstract void Shutdown();

	// Token: 0x0600084E RID: 2126 RVA: 0x00026DB8 File Offset: 0x00024FB8
	protected void SetDefaultTarget()
	{
		TIGameState defaultTarget = this.GetDefaultTarget();
		this.SetTarget(defaultTarget);
		if (defaultTarget != null)
		{
			TIUtilities.GotoSelectedStateUI(defaultTarget, true);
		}
	}

	// Token: 0x0600084F RID: 2127 RVA: 0x00026DE3 File Offset: 0x00024FE3
	public virtual string GetTargetName()
	{
		if (this.currentTarget != null)
		{
			return TIUtilities.GetStateDisplayName(this.currentTarget, this.councilor.faction, false, false, false, false, false);
		}
		return Loc.T("TIMissionTargeting_NoTarget");
	}

	// Token: 0x06000850 RID: 2128 RVA: 0x00026E1C File Offset: 0x0002501C
	protected void SetTarget(TIGameState target)
	{
		if (this.possibleTargets.Contains(target))
		{
			TIGameState currentTarget = this.currentTarget;
			this.currentTarget = target;
			GeneralControlsController.SetUITargetedState(target);
			if (this.currentTarget != null)
			{
				object[] array = (from x in new object[]
					{
						(currentTarget != null) ? currentTarget.ref_region : null,
						this.currentTarget.ref_region
					}.Distinct<object>()
					where x != null
					select x).ToArray<object>();
				GameControl.eventManager.TriggerEvent(new MissionTargettedEvent(this.currentTarget, this.councilor, this.missionTemplate), null, array);
				if (currentTarget != null)
				{
					if (this.currentTarget.isCouncilorState && !currentTarget.isCouncilorState)
					{
						GameControl.eventManager.TriggerEvent(new CouncilorSelectedOffMap(this.currentTarget.ref_councilor), null, new object[] { this.currentTarget.ref_region });
						return;
					}
					if (currentTarget.isCouncilorState && !this.currentTarget.isCouncilorState)
					{
						GameControl.eventManager.TriggerEvent(new CouncilorSelectedOffMap(currentTarget.ref_councilor), null, new object[] { currentTarget.ref_region });
						return;
					}
				}
			}
		}
		else
		{
			if (target == null)
			{
				this.currentTarget = null;
				GeneralControlsController.SetUITargetedState(null);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x00026F83 File Offset: 0x00025183
	public virtual TIGameState GetTargetted()
	{
		return this.currentTarget;
	}

	// Token: 0x06000852 RID: 2130 RVA: 0x00026F8B File Offset: 0x0002518B
	public virtual void Init(TIMissionTemplate missionType, TICouncilorState councilor)
	{
		this.missionTemplate = missionType;
		this.councilor = councilor;
		this.currentTarget = null;
	}

	// Token: 0x06000853 RID: 2131 RVA: 0x00026FA2 File Offset: 0x000251A2
	public virtual void ForceTarget(TIGameState target)
	{
		this.SetTarget(target);
	}

	// Token: 0x06000854 RID: 2132 RVA: 0x00026FAB File Offset: 0x000251AB
	protected void SetActivation(TIMissionTargeting mode)
	{
		base.activated = true;
		GeneralControlsController.SetUIGlobalTargetingMode(this.currentTarget, mode);
	}

	// Token: 0x06000855 RID: 2133 RVA: 0x00026FC0 File Offset: 0x000251C0
	protected void SetShutdown()
	{
		base.activated = false;
		this.SetTarget(null);
		GeneralControlsController.ShutdownUIGlobalTargetingMode(GameControl.control.activePlayer);
	}

	// Token: 0x04000620 RID: 1568
	protected TICouncilorState councilor;
}
