using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003BA RID: 954
public class PadlockPrimaryTargetCommand : TIShipManeuverCommandTemplate
{
	// Token: 0x060011B4 RID: 4532 RVA: 0x000566DF File Offset: 0x000548DF
	public override int IconPosition()
	{
		return 18;
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x000566E3 File Offset: 0x000548E3
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.Padlock;
	}

	// Token: 0x060011B6 RID: 4534 RVA: 0x000566E6 File Offset: 0x000548E6
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return !ship.activeCombatManeuvers.Contains(this.Maneuver());
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x000566FC File Offset: 0x000548FC
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.AvailableDeltaVForCombat_kps() > 0f && ship.CanRotateAndRoll() && !ship.activeCombatManeuvers.Contains(this.Maneuver());
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x00056732 File Offset: 0x00054932
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.activeCombatManeuvers.Clear();
		ship.faction.playerControl.StartAction(new AddCombatManeuverAction(ship, this.Maneuver()));
		base.OnExecuteCommand(ship);
	}
}
