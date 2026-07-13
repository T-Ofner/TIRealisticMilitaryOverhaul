using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000399 RID: 921
public class FleetDefensiveManeuversCommand : TIFleetManeuverCommandTemplate
{
	// Token: 0x060010E9 RID: 4329 RVA: 0x000550D2 File Offset: 0x000532D2
	public override int IconPosition()
	{
		return 13;
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x000550D6 File Offset: 0x000532D6
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.DefensiveManuevers;
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x000550DA File Offset: 0x000532DA
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		if (base.PlayerCanIssueCommand(playerShips))
		{
			return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() > 0f && x.CanRotateAndRoll());
		}
		return false;
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x0005510C File Offset: 0x0005330C
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(DefensiveManeuversCommand)).GetTemplate();
	}
}
