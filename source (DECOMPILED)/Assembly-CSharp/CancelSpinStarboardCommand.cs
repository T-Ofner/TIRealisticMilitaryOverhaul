using System;

// Token: 0x020003B7 RID: 951
public class CancelSpinStarboardCommand : CancelSpinCommand
{
	// Token: 0x060011A4 RID: 4516 RVA: 0x000565F9 File Offset: 0x000547F9
	public override int IconPosition()
	{
		return 17;
	}

	// Token: 0x060011A5 RID: 4517 RVA: 0x000565FD File Offset: 0x000547FD
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.CancelSpinStarboard;
	}

	// Token: 0x060011A6 RID: 4518 RVA: 0x00056601 File Offset: 0x00054801
	public override CombatManeuver CancelManeuver()
	{
		return CombatManeuver.SpinStarboard;
	}
}
