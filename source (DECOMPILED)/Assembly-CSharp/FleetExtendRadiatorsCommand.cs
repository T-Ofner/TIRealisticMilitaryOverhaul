using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000380 RID: 896
public class FleetExtendRadiatorsCommand : TIFleetCommandTemplate
{
	// Token: 0x0600104A RID: 4170 RVA: 0x00054306 File Offset: 0x00052506
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		if (base.PlayerCanIssueCommand(playerShips))
		{
			return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.canIssueExtendRadiatorsCommand && !x.PartDestroyed(x.radiatorModule));
		}
		return false;
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x00054338 File Offset: 0x00052538
	public override List<TISpaceShipState> GetEligibleShips(List<TISpaceShipState> playerShips)
	{
		return (from x in base.GetEligibleShips(playerShips)
			where x.canIssueExtendRadiatorsCommand
			select x).ToList<TISpaceShipState>();
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x0005436A File Offset: 0x0005256A
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(ExtendRadiatorsCommand)).GetTemplate();
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x0005439A File Offset: 0x0005259A
	public override int IconPosition()
	{
		return 3;
	}
}
