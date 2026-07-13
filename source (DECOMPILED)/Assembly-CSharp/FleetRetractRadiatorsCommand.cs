using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000381 RID: 897
public class FleetRetractRadiatorsCommand : TIFleetCommandTemplate
{
	// Token: 0x0600104F RID: 4175 RVA: 0x000543A5 File Offset: 0x000525A5
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		if (base.PlayerCanIssueCommand(playerShips))
		{
			return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.canIssueRetractRadiatorsCommand && !x.PartDestroyed(x.radiatorModule));
		}
		return false;
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x000543D7 File Offset: 0x000525D7
	public override List<TISpaceShipState> GetEligibleShips(List<TISpaceShipState> playerShips)
	{
		return (from x in base.GetEligibleShips(playerShips)
			where x.canIssueRetractRadiatorsCommand
			select x).ToList<TISpaceShipState>();
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x00054409 File Offset: 0x00052609
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(RetractRadiatorsCommand)).GetTemplate();
	}

	// Token: 0x06001052 RID: 4178 RVA: 0x00054439 File Offset: 0x00052639
	public override int IconPosition()
	{
		return 4;
	}
}
