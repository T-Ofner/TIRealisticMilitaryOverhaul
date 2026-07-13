using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003BB RID: 955
public class CancelPadlockPrimaryTargetCommand : TIShipManeuverCommandTemplate
{
	// Token: 0x060011BA RID: 4538 RVA: 0x0005676A File Offset: 0x0005496A
	public override int IconPosition()
	{
		return 18;
	}

	// Token: 0x060011BB RID: 4539 RVA: 0x0005676E File Offset: 0x0005496E
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.CancelPadlock;
	}

	// Token: 0x060011BC RID: 4540 RVA: 0x00056771 File Offset: 0x00054971
	public CombatManeuver CancelManeuver()
	{
		return CombatManeuver.Padlock;
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x00056774 File Offset: 0x00054974
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return ship.activeCombatManeuvers.Contains(this.CancelManeuver());
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x00056787 File Offset: 0x00054987
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.activeCombatManeuvers.Contains(this.CancelManeuver());
	}

	// Token: 0x060011BF RID: 4543 RVA: 0x000567A5 File Offset: 0x000549A5
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new CancelCombatManeuverAction(ship, this.CancelManeuver()));
		base.OnExecuteCommand(ship);
	}
}
