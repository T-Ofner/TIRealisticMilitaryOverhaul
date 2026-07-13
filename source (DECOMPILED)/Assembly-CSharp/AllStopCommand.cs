using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003B8 RID: 952
public class AllStopCommand : TIShipManeuverCommandTemplate
{
	// Token: 0x060011A8 RID: 4520 RVA: 0x0005660D File Offset: 0x0005480D
	public override int IconPosition()
	{
		return 16;
	}

	// Token: 0x060011A9 RID: 4521 RVA: 0x00056611 File Offset: 0x00054811
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.AllStop;
	}

	// Token: 0x060011AA RID: 4522 RVA: 0x00056615 File Offset: 0x00054815
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.AvailableDeltaVForCombat_kps() > 0f && ship.CanRotateAndRoll() && !ship.activeCombatManeuvers.Contains(this.Maneuver());
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x0005664B File Offset: 0x0005484B
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.activeCombatManeuvers.Clear();
		base.OnCommandExecute(ship, target);
	}
}
