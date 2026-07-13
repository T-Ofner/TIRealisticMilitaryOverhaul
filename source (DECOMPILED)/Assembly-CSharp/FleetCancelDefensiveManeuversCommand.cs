using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200039A RID: 922
public class FleetCancelDefensiveManeuversCommand : TIFleetManeuverCommandTemplate
{
	// Token: 0x060010EE RID: 4334 RVA: 0x00055144 File Offset: 0x00053344
	public override int IconPosition()
	{
		return 13;
	}

	// Token: 0x060010EF RID: 4335 RVA: 0x00055148 File Offset: 0x00053348
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.CancelDefensiveManeuvers;
	}

	// Token: 0x060010F0 RID: 4336 RVA: 0x0005514C File Offset: 0x0005334C
	public CombatManeuver CancelManeuver()
	{
		return CombatManeuver.DefensiveManuevers;
	}

	// Token: 0x060010F1 RID: 4337 RVA: 0x00055150 File Offset: 0x00053350
	public override bool CommandVisibleToPlayer(List<TISpaceShipState> playerShips)
	{
		return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.activeCombatManeuvers.Contains(this.CancelManeuver()));
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x00055164 File Offset: 0x00053364
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() > 0f && x.activeCombatManeuvers.Contains(this.CancelManeuver()));
	}

	// Token: 0x060010F3 RID: 4339 RVA: 0x00055183 File Offset: 0x00053383
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(CancelDefensiveManeuversCommand)).GetTemplate();
	}
}
