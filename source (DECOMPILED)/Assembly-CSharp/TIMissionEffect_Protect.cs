using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020001DA RID: 474
public class TIMissionEffect_Protect : TIMissionEffect
{
	// Token: 0x0600069A RID: 1690 RVA: 0x0001FD81 File Offset: 0x0001DF81
	public override string ApplyEffect(TIMissionState mission, TIGameState target, TIMissionOutcome outcome = TIMissionOutcome.Success)
	{
		mission.councilor.ProtectTarget(target);
		return string.Empty;
	}
}
