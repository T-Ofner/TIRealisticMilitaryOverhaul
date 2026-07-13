using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000393 RID: 915
public class FleetPadlockPrimaryTargetCommand : TIFleetManeuverCommandTemplate
{
	// Token: 0x060010BA RID: 4282 RVA: 0x00054CDD File Offset: 0x00052EDD
	public override int IconPosition()
	{
		return 18;
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x00054CE1 File Offset: 0x00052EE1
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.Padlock;
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x00054CE4 File Offset: 0x00052EE4
	public override bool CommandVisibleToPlayer(List<TISpaceShipState> playerShips)
	{
		return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => !x.activeCombatManeuvers.Contains(this.Maneuver()));
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x00054CF8 File Offset: 0x00052EF8
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() > 0f && x.CanRotateAndRoll() && !x.activeCombatManeuvers.Contains(this.Maneuver()));
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x00054D17 File Offset: 0x00052F17
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(PadlockPrimaryTargetCommand)).GetTemplate();
	}
}
