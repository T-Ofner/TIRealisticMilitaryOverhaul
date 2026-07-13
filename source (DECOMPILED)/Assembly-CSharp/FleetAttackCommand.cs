using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000385 RID: 901
public class FleetAttackCommand : TIFleetCommandTemplate
{
	// Token: 0x06001067 RID: 4199 RVA: 0x00054652 File Offset: 0x00052852
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && this.GetEligibleShips(playerShips).Count > 0;
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x0005466E File Offset: 0x0005286E
	public override List<TISpaceShipState> GetEligibleShips(List<TISpaceShipState> playerShips)
	{
		return (from x in base.GetEligibleShips(playerShips)
			where x.allWeaponTemplates.Any<TIShipWeaponTemplate>((TIShipWeaponTemplate y) => y.attackMode)
			select x).ToList<TISpaceShipState>();
	}

	// Token: 0x06001069 RID: 4201 RVA: 0x000546A0 File Offset: 0x000528A0
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(AttackCommand)).GetTemplate();
	}

	// Token: 0x0600106A RID: 4202 RVA: 0x000546D0 File Offset: 0x000528D0
	public override int IconPosition()
	{
		return 8;
	}
}
