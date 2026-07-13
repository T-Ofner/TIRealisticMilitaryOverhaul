using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000391 RID: 913
public class FleetAllStopCommand : TIFleetManeuverCommandTemplate
{
	// Token: 0x060010AB RID: 4267 RVA: 0x00054BA5 File Offset: 0x00052DA5
	public override int IconPosition()
	{
		return 16;
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x00054BA9 File Offset: 0x00052DA9
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.AllStop;
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x00054BAD File Offset: 0x00052DAD
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() > 0f && x.CanRotateAndRoll() && !x.activeCombatManeuvers.Contains(this.Maneuver()));
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x00054BCC File Offset: 0x00052DCC
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(AllStopCommand)).GetTemplate();
	}
}
