using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001C4 RID: 452
public abstract class TIMissionEffect
{
	// Token: 0x0600065F RID: 1631
	public abstract string ApplyEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success);

	// Token: 0x06000660 RID: 1632 RVA: 0x0001D4AB File Offset: 0x0001B6AB
	public virtual bool HasDelayedEffect()
	{
		return false;
	}

	// Token: 0x06000661 RID: 1633 RVA: 0x0001D4AE File Offset: 0x0001B6AE
	public virtual void ApplyDelayedEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success, string dataName = "")
	{
	}

	// Token: 0x06000662 RID: 1634 RVA: 0x0001D4B0 File Offset: 0x0001B6B0
	protected bool MissionSuccess(TIMissionOutcome outcome)
	{
		return outcome == TIMissionOutcome.Success || outcome == TIMissionOutcome.CriticalSuccess;
	}

	// Token: 0x06000663 RID: 1635 RVA: 0x0001D4BC File Offset: 0x0001B6BC
	protected bool MissionFailure(TIMissionOutcome outcome)
	{
		return outcome == TIMissionOutcome.Failure || outcome == TIMissionOutcome.CriticalFailure;
	}
}
