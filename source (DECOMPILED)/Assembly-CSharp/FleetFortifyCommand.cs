using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000388 RID: 904
public class FleetFortifyCommand : TIFleetCommandTemplate
{
	// Token: 0x06001076 RID: 4214 RVA: 0x000547E9 File Offset: 0x000529E9
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && this.GetEligibleShips(playerShips).Count > 0;
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x00054805 File Offset: 0x00052A05
	public override List<TISpaceShipState> GetEligibleShips(List<TISpaceShipState> playerShips)
	{
		return playerShips.Where<TISpaceShipState>((TISpaceShipState x) => !x.combatAIControl && x.allWeaponTemplates.Count > 0).ToList<TISpaceShipState>();
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x00054831 File Offset: 0x00052A31
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(FortifyCommand)).GetTemplate();
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x00054861 File Offset: 0x00052A61
	public override int IconPosition()
	{
		return 11;
	}
}
