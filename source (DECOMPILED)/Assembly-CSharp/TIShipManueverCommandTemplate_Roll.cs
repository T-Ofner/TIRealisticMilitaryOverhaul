using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003B1 RID: 945
public abstract class TIShipManueverCommandTemplate_Roll : TIShipManeuverCommandTemplate
{
	// Token: 0x06001185 RID: 4485 RVA: 0x00056452 File Offset: 0x00054652
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && !ship.SystemDestroyed(ShipSystem.VectorThrusters) && !ship.Rolling() && !ship.PerformingCombatManeuver(TIShipManeuverCommandTemplate.exclusiveManeuvers);
	}

	// Token: 0x06001186 RID: 4486 RVA: 0x0005647F File Offset: 0x0005467F
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new AddCombatManeuverAction(ship, this.Maneuver()));
		base.OnExecuteCommand(ship);
	}
}
