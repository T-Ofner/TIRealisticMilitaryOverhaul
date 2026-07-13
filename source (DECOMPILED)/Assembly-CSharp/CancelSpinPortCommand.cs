using System;

// Token: 0x020003B6 RID: 950
public class CancelSpinPortCommand : CancelSpinCommand
{
	// Token: 0x060011A0 RID: 4512 RVA: 0x000565E6 File Offset: 0x000547E6
	public override int IconPosition()
	{
		return 15;
	}

	// Token: 0x060011A1 RID: 4513 RVA: 0x000565EA File Offset: 0x000547EA
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.CancelSpinPort;
	}

	// Token: 0x060011A2 RID: 4514 RVA: 0x000565EE File Offset: 0x000547EE
	public override CombatManeuver CancelManeuver()
	{
		return CombatManeuver.SpinPort;
	}
}
