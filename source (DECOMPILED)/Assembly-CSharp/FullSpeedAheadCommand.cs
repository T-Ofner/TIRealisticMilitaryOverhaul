using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003BC RID: 956
public class FullSpeedAheadCommand : TIShipManeuverCommandTemplate
{
	// Token: 0x060011C1 RID: 4545 RVA: 0x000567D2 File Offset: 0x000549D2
	public override int IconPosition()
	{
		return 12;
	}

	// Token: 0x060011C2 RID: 4546 RVA: 0x000567D6 File Offset: 0x000549D6
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.FullSpeedAhead;
	}

	// Token: 0x060011C3 RID: 4547 RVA: 0x000567DA File Offset: 0x000549DA
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.AvailableDeltaVForCombat_kps() > 0f && ship.ThrustEffectivenessRatio > 0f;
	}

	// Token: 0x060011C4 RID: 4548 RVA: 0x00056801 File Offset: 0x00054A01
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.activeCombatManeuvers.Clear();
		base.OnCommandExecute(ship, target);
	}
}
