using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000387 RID: 903
public class FleetDefensiveCommand : TIFleetCommandTemplate
{
	// Token: 0x06001071 RID: 4209 RVA: 0x00054765 File Offset: 0x00052965
	public override bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips)
	{
		return base.PlayerCanIssueCommand(playerShips) && this.GetEligibleShips(playerShips).Count > 0;
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x00054781 File Offset: 0x00052981
	public override List<TISpaceShipState> GetEligibleShips(List<TISpaceShipState> playerShips)
	{
		return playerShips.Where<TISpaceShipState>(delegate(TISpaceShipState x)
		{
			if (!x.combatAIControl)
			{
				return x.allWeaponTemplates.Any<TIShipWeaponTemplate>((TIShipWeaponTemplate y) => y.defenseMode);
			}
			return false;
		}).ToList<TISpaceShipState>();
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x000547AD File Offset: 0x000529AD
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(DefensiveCommand)).GetTemplate();
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x000547DD File Offset: 0x000529DD
	public override int IconPosition()
	{
		return 10;
	}
}
