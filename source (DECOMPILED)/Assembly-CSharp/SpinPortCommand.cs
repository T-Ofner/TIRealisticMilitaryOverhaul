using System;

// Token: 0x020003B3 RID: 947
public class SpinPortCommand : TIShipManueverCommandTemplate_Spin
{
	// Token: 0x0600118F RID: 4495 RVA: 0x0005653B File Offset: 0x0005473B
	public override int IconPosition()
	{
		return 15;
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x0005653F File Offset: 0x0005473F
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.SpinPort;
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x00056542 File Offset: 0x00054742
	public override CombatManeuver OppositeManeuver()
	{
		return CombatManeuver.SpinStarboard;
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x00056546 File Offset: 0x00054746
	public override CombatManeuver CancelManeuver()
	{
		return CombatManeuver.CancelSpinPort;
	}

	// Token: 0x06001193 RID: 4499 RVA: 0x0005654A File Offset: 0x0005474A
	public override CombatManeuver CancelOppositeManeuver()
	{
		return CombatManeuver.CancelSpinStarboard;
	}
}
