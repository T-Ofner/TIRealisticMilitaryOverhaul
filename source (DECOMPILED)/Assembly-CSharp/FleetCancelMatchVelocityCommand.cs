using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000398 RID: 920
public class FleetCancelMatchVelocityCommand : TIFleetManeuverCommandTemplate
{
	// Token: 0x060010E0 RID: 4320 RVA: 0x00055026 File Offset: 0x00053226
	public override int IconPosition()
	{
		return 20;
	}

	// Token: 0x060010E1 RID: 4321 RVA: 0x0005502A File Offset: 0x0005322A
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.CancelMatchVelocity;
	}

	// Token: 0x060010E2 RID: 4322 RVA: 0x0005502E File Offset: 0x0005322E
	public CombatManeuver CancelManeuver()
	{
		return CombatManeuver.MatchVelocity;
	}

	// Token: 0x060010E3 RID: 4323 RVA: 0x00055032 File Offset: 0x00053232
	public override bool CommandVisibleToPlayer(List<TISpaceShipState> playerShips)
	{
		return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.activeCombatManeuvers.Contains(this.CancelManeuver()));
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x00055046 File Offset: 0x00053246
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() > 0f && x.activeCombatManeuvers.Contains(this.CancelManeuver()));
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x00055065 File Offset: 0x00053265
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(CancelMatchVelocityCommand)).GetTemplate();
	}
}
