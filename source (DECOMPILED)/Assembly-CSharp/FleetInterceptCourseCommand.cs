using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000396 RID: 918
public class FleetInterceptCourseCommand : TIFleetManeuverCommandTemplate
{
	// Token: 0x060010D0 RID: 4304 RVA: 0x00054E9F File Offset: 0x0005309F
	public override int IconPosition()
	{
		return 14;
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x00054EA3 File Offset: 0x000530A3
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.InterceptCourse;
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x00054EA7 File Offset: 0x000530A7
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		if (base.PlayerCanIssueCommand(playerShips))
		{
			return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() > 0f && x.CanRotateAndRoll() && x.combatPrimaryTarget != null);
		}
		return false;
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x00054ED9 File Offset: 0x000530D9
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(InterceptCourseCommand)).GetTemplate();
	}
}
