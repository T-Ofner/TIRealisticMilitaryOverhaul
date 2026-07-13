using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000394 RID: 916
public class FleetCancelPadlockPrimaryTargetCommand : TIFleetManeuverCommandTemplate
{
	// Token: 0x060010C2 RID: 4290 RVA: 0x00054D92 File Offset: 0x00052F92
	public override int IconPosition()
	{
		return 18;
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x00054D96 File Offset: 0x00052F96
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.CancelPadlock;
	}

	// Token: 0x060010C4 RID: 4292 RVA: 0x00054D99 File Offset: 0x00052F99
	public CombatManeuver CancelManeuver()
	{
		return CombatManeuver.Padlock;
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x00054D9C File Offset: 0x00052F9C
	public override bool CommandVisibleToPlayer(List<TISpaceShipState> playerShips)
	{
		return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.activeCombatManeuvers.Contains(this.CancelManeuver()));
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x00054DB0 File Offset: 0x00052FB0
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.activeCombatManeuvers.Contains(this.CancelManeuver()));
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x00054DCF File Offset: 0x00052FCF
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(CancelPadlockPrimaryTargetCommand)).GetTemplate();
	}
}
