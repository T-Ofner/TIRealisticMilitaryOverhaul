using System;

// Token: 0x020003B4 RID: 948
public class SpinStarboardCommand : TIShipManueverCommandTemplate_Spin
{
	// Token: 0x06001195 RID: 4501 RVA: 0x00056556 File Offset: 0x00054756
	public override int IconPosition()
	{
		return 17;
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x0005655A File Offset: 0x0005475A
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.SpinStarboard;
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x0005655E File Offset: 0x0005475E
	public override CombatManeuver OppositeManeuver()
	{
		return CombatManeuver.SpinPort;
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x00056561 File Offset: 0x00054761
	public override CombatManeuver CancelManeuver()
	{
		return CombatManeuver.CancelSpinStarboard;
	}

	// Token: 0x06001199 RID: 4505 RVA: 0x00056565 File Offset: 0x00054765
	public override CombatManeuver CancelOppositeManeuver()
	{
		return CombatManeuver.CancelSpinPort;
	}
}
