using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003C0 RID: 960
public class DefensiveManeuversCommand : TIShipManeuverCommandTemplate
{
	// Token: 0x060011DD RID: 4573 RVA: 0x000569C6 File Offset: 0x00054BC6
	public override int IconPosition()
	{
		return 13;
	}

	// Token: 0x060011DE RID: 4574 RVA: 0x000569CA File Offset: 0x00054BCA
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.DefensiveManuevers;
	}

	// Token: 0x060011DF RID: 4575 RVA: 0x000569CE File Offset: 0x00054BCE
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.AvailableDeltaVForCombat_kps() > 0f && ship.CanRotateAndRoll() && !ship.activeCombatManeuvers.Contains(this.Maneuver());
	}

	// Token: 0x060011E0 RID: 4576 RVA: 0x00056A04 File Offset: 0x00054C04
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.activeCombatManeuvers.Clear();
		base.OnCommandExecute(ship, target);
	}
}
