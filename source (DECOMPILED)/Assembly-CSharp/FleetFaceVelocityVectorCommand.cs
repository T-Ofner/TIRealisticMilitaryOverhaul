using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200039B RID: 923
public class FleetFaceVelocityVectorCommand : TIFleetManeuverCommandTemplate
{
	// Token: 0x060010F7 RID: 4343 RVA: 0x000551F0 File Offset: 0x000533F0
	public override int IconPosition()
	{
		return 19;
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x000551F4 File Offset: 0x000533F4
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.FaceVelocityVector;
	}

	// Token: 0x060010F9 RID: 4345 RVA: 0x000551F8 File Offset: 0x000533F8
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		if (base.PlayerCanIssueCommand(playerShips))
		{
			return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.AvailableDeltaVForCombat_kps() > 0f && x.CanRotateAndRoll());
		}
		return false;
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x0005522A File Offset: 0x0005342A
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(FaceVelocityVectorCommand)).GetTemplate();
	}
}
