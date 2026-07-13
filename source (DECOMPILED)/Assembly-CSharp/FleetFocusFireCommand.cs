using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000384 RID: 900
public class FleetFocusFireCommand : TIFleetCommandTemplate
{
	// Token: 0x06001062 RID: 4194 RVA: 0x000545C9 File Offset: 0x000527C9
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && this.GetEligibleShips(playerShips).Count > 0;
	}

	// Token: 0x06001063 RID: 4195 RVA: 0x000545E5 File Offset: 0x000527E5
	public override List<TISpaceShipState> GetEligibleShips(List<TISpaceShipState> playerShips)
	{
		return (from x in base.GetEligibleShips(playerShips)
			where x.allWeaponTemplates.Any<TIShipWeaponTemplate>((TIShipWeaponTemplate y) => y.attackMode)
			select x).ToList<TISpaceShipState>();
	}

	// Token: 0x06001064 RID: 4196 RVA: 0x00054617 File Offset: 0x00052817
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(FocusFireCommand)).GetTemplate();
	}

	// Token: 0x06001065 RID: 4197 RVA: 0x00054647 File Offset: 0x00052847
	public override int IconPosition()
	{
		return 7;
	}
}
