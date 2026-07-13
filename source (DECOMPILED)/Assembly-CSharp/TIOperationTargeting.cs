using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Audio;

// Token: 0x020002D9 RID: 729
public abstract class TIOperationTargeting : TITargeting
{
	// Token: 0x06000ACF RID: 2767
	public abstract TIGameState GetDefaultTarget();

	// Token: 0x06000AD0 RID: 2768 RVA: 0x0003C3EF File Offset: 0x0003A5EF
	public TIGameState GetDefaultTargetOrNull()
	{
		if (this.possibleTargets.Count <= 0)
		{
			return null;
		}
		return this.GetDefaultTarget();
	}

	// Token: 0x06000AD1 RID: 2769
	public abstract void Activate(TIGameState forceTarget = null);

	// Token: 0x06000AD2 RID: 2770
	public abstract void Shutdown();

	// Token: 0x06000AD3 RID: 2771
	public abstract OperationTargetingUIType UIType();

	// Token: 0x06000AD4 RID: 2772 RVA: 0x0003C407 File Offset: 0x0003A607
	public TIGameState GetTargetted()
	{
		return this.currentTarget;
	}

	// Token: 0x06000AD5 RID: 2773 RVA: 0x0003C40F File Offset: 0x0003A60F
	public string GetTargetName()
	{
		if (!(this.currentTarget != null))
		{
			return Loc.T("UI.Operations.NoTarget");
		}
		return TIUtilities.GetStateDisplayName(this.currentTarget, GameControl.control.activePlayer, false, false, false, false, true);
	}

	// Token: 0x06000AD6 RID: 2774 RVA: 0x0003C444 File Offset: 0x0003A644
	protected void SetDefaultTarget(TIGameState forceTarget = null)
	{
		if (forceTarget != null)
		{
			this.AttemptSetTarget(forceTarget);
		}
		if (forceTarget == null || this.currentTarget == null)
		{
			TIGameState defaultTargetOrNull = this.GetDefaultTargetOrNull();
			if (defaultTargetOrNull != null)
			{
				this.AttemptSetTarget(defaultTargetOrNull);
			}
		}
	}

	// Token: 0x06000AD7 RID: 2775 RVA: 0x0003C48F File Offset: 0x0003A68F
	public virtual void ForceTarget(TIGameState target)
	{
		this.AttemptSetTarget(target);
	}

	// Token: 0x06000AD8 RID: 2776 RVA: 0x0003C498 File Offset: 0x0003A698
	protected void AttemptSetTarget(TIGameState target)
	{
		if (this.possibleTargets.Contains(target))
		{
			this.currentTarget = target;
			if (base.activated && !GeneralControlsController.ActivePlayerAsset(target))
			{
				if (this.operationType is TISpaceBodyOperationTemplate)
				{
					TIUtilities.GotoGameState(target, false, true, false, false, false, -1f);
					GeneralControlsController.SetUITargetedState(this.currentTarget);
				}
				else
				{
					TIUtilities.GotoSelectedStateUI(target, false);
				}
			}
			else
			{
				GeneralControlsController.SetUITargetedState(this.currentTarget);
			}
			if (this.currentTarget != null)
			{
				GameControl.eventManager.TriggerEvent(new OperationTargettedEvent(this.currentTarget, this.actorState), null, Array.Empty<object>());
				return;
			}
		}
		else
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
			this.currentTarget = null;
		}
	}

	// Token: 0x06000AD9 RID: 2777 RVA: 0x0003C54E File Offset: 0x0003A74E
	public virtual void Init(IOperation operationType, TIGameState actorState, TIGameState defaultTarget = null)
	{
		this.operationType = operationType;
		this.actorState = actorState;
		this.possibleTargets = operationType.GetPossibleTargets(actorState, null);
	}

	// Token: 0x06000ADA RID: 2778 RVA: 0x0003C56C File Offset: 0x0003A76C
	protected void SetActivation(TIOperationTargeting mode)
	{
		base.activated = true;
		GeneralControlsController.SetUIGlobalTargetingMode(this.currentTarget, mode);
	}

	// Token: 0x06000ADB RID: 2779 RVA: 0x0003C581 File Offset: 0x0003A781
	protected void SetShutdown()
	{
		base.activated = false;
		GeneralControlsController.ShutdownUIGlobalTargetingMode(GameControl.control.activePlayer);
	}

	// Token: 0x04000E3D RID: 3645
	protected IOperation operationType;

	// Token: 0x04000E3E RID: 3646
	protected TIGameState actorState;
}
