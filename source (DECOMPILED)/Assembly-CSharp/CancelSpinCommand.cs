using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003B5 RID: 949
public abstract class CancelSpinCommand : TIShipManeuverCommandTemplate
{
	// Token: 0x0600119B RID: 4507 RVA: 0x00056571 File Offset: 0x00054771
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return base.CommandVisibleToActor(ship) && ship.PerformingCombatManeuver(this.CancelManeuver());
	}

	// Token: 0x0600119C RID: 4508 RVA: 0x0005658A File Offset: 0x0005478A
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.PerformingCombatManeuver(this.CancelManeuver()) && !ship.PerformingCombatManeuver(this.Maneuver()) && ship.CanRotateAndRoll();
	}

	// Token: 0x0600119D RID: 4509
	public abstract CombatManeuver CancelManeuver();

	// Token: 0x0600119E RID: 4510 RVA: 0x000565B9 File Offset: 0x000547B9
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new CancelCombatManeuverAction(ship, this.CancelManeuver()));
		base.OnExecuteCommand(ship);
	}
}
