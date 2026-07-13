using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200037E RID: 894
public class FleetClearTargetCommand : TIFleetCommandTemplate
{
	// Token: 0x0600103B RID: 4155 RVA: 0x00054156 File Offset: 0x00052356
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		if (base.PlayerCanIssueCommand(playerShips))
		{
			return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => x.combatPrimaryTarget != null);
		}
		return false;
	}

	// Token: 0x0600103C RID: 4156 RVA: 0x00054188 File Offset: 0x00052388
	public override List<TISpaceShipState> GetEligibleShips(List<TISpaceShipState> playerShips)
	{
		return (from x in base.GetEligibleShips(playerShips)
			where x.combatPrimaryTarget != null
			select x).ToList<TISpaceShipState>();
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x000541BA File Offset: 0x000523BA
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(ClearTargetCommand)).GetTemplate();
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x000541EA File Offset: 0x000523EA
	public override int IconPosition()
	{
		return 1;
	}
}
