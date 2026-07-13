using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000395 RID: 917
public class FleetFullSpeedAheadCommand : TIFleetManeuverCommandTemplate
{
	// Token: 0x060010CB RID: 4299 RVA: 0x00054E2D File Offset: 0x0005302D
	public override int IconPosition()
	{
		return 12;
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x00054E31 File Offset: 0x00053031
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.FullSpeedAhead;
	}

	// Token: 0x060010CD RID: 4301 RVA: 0x00054E35 File Offset: 0x00053035
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		if (base.PlayerCanIssueCommand(playerShips))
		{
			return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() > 0f && x.ThrustEffectivenessRatio > 0f);
		}
		return false;
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x00054E67 File Offset: 0x00053067
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(FullSpeedAheadCommand)).GetTemplate();
	}
}
