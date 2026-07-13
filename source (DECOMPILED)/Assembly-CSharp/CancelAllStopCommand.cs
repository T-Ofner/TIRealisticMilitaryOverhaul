using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003B9 RID: 953
public class CancelAllStopCommand : TIShipManeuverCommandTemplate
{
	// Token: 0x060011AD RID: 4525 RVA: 0x00056668 File Offset: 0x00054868
	public override int IconPosition()
	{
		return 16;
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x0005666C File Offset: 0x0005486C
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.CancelAllStop;
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x00056670 File Offset: 0x00054870
	public CombatManeuver CancelManeuver()
	{
		return CombatManeuver.AllStop;
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x00056674 File Offset: 0x00054874
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return ship.activeCombatManeuvers.Contains(this.CancelManeuver());
	}

	// Token: 0x060011B1 RID: 4529 RVA: 0x00056687 File Offset: 0x00054887
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.AvailableDeltaVForCombat_kps() > 0f && ship.activeCombatManeuvers.Contains(this.CancelManeuver());
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x000566B2 File Offset: 0x000548B2
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new CancelCombatManeuverAction(ship, this.CancelManeuver()));
		base.OnExecuteCommand(ship);
	}
}
