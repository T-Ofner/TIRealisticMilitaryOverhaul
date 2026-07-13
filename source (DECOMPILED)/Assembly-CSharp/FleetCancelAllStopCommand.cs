using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000392 RID: 914
public class FleetCancelAllStopCommand : TIFleetManeuverCommandTemplate
{
	// Token: 0x060010B1 RID: 4273 RVA: 0x00054C31 File Offset: 0x00052E31
	public override int IconPosition()
	{
		return 16;
	}

	// Token: 0x060010B2 RID: 4274 RVA: 0x00054C35 File Offset: 0x00052E35
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.CancelAllStop;
	}

	// Token: 0x060010B3 RID: 4275 RVA: 0x00054C39 File Offset: 0x00052E39
	public CombatManeuver CancelManeuver()
	{
		return CombatManeuver.AllStop;
	}

	// Token: 0x060010B4 RID: 4276 RVA: 0x00054C3D File Offset: 0x00052E3D
	public override bool CommandVisibleToPlayer(List<TISpaceShipState> playerShips)
	{
		return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.activeCombatManeuvers.Contains(this.CancelManeuver()));
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x00054C51 File Offset: 0x00052E51
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() > 0f && x.activeCombatManeuvers.Contains(this.CancelManeuver()));
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x00054C70 File Offset: 0x00052E70
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(CancelAllStopCommand)).GetTemplate();
	}
}
