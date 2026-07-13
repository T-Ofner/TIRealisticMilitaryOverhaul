using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003C1 RID: 961
public class CancelDefensiveManeuversCommand : TIShipManeuverCommandTemplate
{
	// Token: 0x060011E2 RID: 4578 RVA: 0x00056A21 File Offset: 0x00054C21
	public override int IconPosition()
	{
		return 13;
	}

	// Token: 0x060011E3 RID: 4579 RVA: 0x00056A25 File Offset: 0x00054C25
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.CancelDefensiveManeuvers;
	}

	// Token: 0x060011E4 RID: 4580 RVA: 0x00056A29 File Offset: 0x00054C29
	public CombatManeuver CancelManeuver()
	{
		return CombatManeuver.DefensiveManuevers;
	}

	// Token: 0x060011E5 RID: 4581 RVA: 0x00056A2D File Offset: 0x00054C2D
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return ship.activeCombatManeuvers.Contains(this.CancelManeuver());
	}

	// Token: 0x060011E6 RID: 4582 RVA: 0x00056A40 File Offset: 0x00054C40
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.AvailableDeltaVForCombat_kps() > 0f && ship.activeCombatManeuvers.Contains(this.CancelManeuver());
	}

	// Token: 0x060011E7 RID: 4583 RVA: 0x00056A6B File Offset: 0x00054C6B
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new CancelCombatManeuverAction(ship, this.CancelManeuver()));
		base.OnExecuteCommand(ship);
	}
}
