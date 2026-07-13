using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200038A RID: 906
public abstract class TIFleetManueverCommandTemplate_Roll : TIFleetManeuverCommandTemplate
{
	// Token: 0x06001082 RID: 4226 RVA: 0x0005491B File Offset: 0x00052B1B
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		if (base.PlayerCanIssueCommand(playerShips))
		{
			return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => !x.SystemDestroyed(ShipSystem.VectorThrusters) && !x.Rolling() && !x.PerformingCombatManeuver(TIFleetManeuverCommandTemplate.exclusiveManeuvers));
		}
		return false;
	}
}
