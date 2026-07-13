using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000386 RID: 902
public class FleetBalancedCommand : TIFleetCommandTemplate
{
	// Token: 0x0600106C RID: 4204 RVA: 0x000546DB File Offset: 0x000528DB
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && this.GetEligibleShips(playerShips).Count > 0;
	}

	// Token: 0x0600106D RID: 4205 RVA: 0x000546F7 File Offset: 0x000528F7
	public override List<TISpaceShipState> GetEligibleShips(List<TISpaceShipState> playerShips)
	{
		return (from x in base.GetEligibleShips(playerShips)
			where x.allWeaponTemplates.Any<TIShipWeaponTemplate>((TIShipWeaponTemplate y) => y.attackMode)
			select x).ToList<TISpaceShipState>();
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x00054729 File Offset: 0x00052929
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(BalancedCommand)).GetTemplate();
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x00054759 File Offset: 0x00052959
	public override int IconPosition()
	{
		return 9;
	}
}
