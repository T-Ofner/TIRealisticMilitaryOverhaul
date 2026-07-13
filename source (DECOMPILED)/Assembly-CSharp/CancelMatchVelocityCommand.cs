using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003BF RID: 959
public class CancelMatchVelocityCommand : TIShipManeuverCommandTemplate
{
	// Token: 0x060011D6 RID: 4566 RVA: 0x00056939 File Offset: 0x00054B39
	public override int IconPosition()
	{
		return 20;
	}

	// Token: 0x060011D7 RID: 4567 RVA: 0x0005693D File Offset: 0x00054B3D
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.CancelMatchVelocity;
	}

	// Token: 0x060011D8 RID: 4568 RVA: 0x00056941 File Offset: 0x00054B41
	public CombatManeuver CancelManeuver()
	{
		return CombatManeuver.MatchVelocity;
	}

	// Token: 0x060011D9 RID: 4569 RVA: 0x00056945 File Offset: 0x00054B45
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return ship.activeCombatManeuvers.Contains(this.CancelManeuver());
	}

	// Token: 0x060011DA RID: 4570 RVA: 0x00056958 File Offset: 0x00054B58
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.AvailableDeltaVForCombat_kps() > 0f && ship.activeCombatManeuvers.Contains(this.CancelManeuver());
	}

	// Token: 0x060011DB RID: 4571 RVA: 0x00056983 File Offset: 0x00054B83
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new CancelCombatManeuverAction(ship, this.CancelManeuver()));
		ship.faction.playerControl.StartAction(new ClearManeuverTargetAction(ship));
		base.OnExecuteCommand(ship);
	}
}
