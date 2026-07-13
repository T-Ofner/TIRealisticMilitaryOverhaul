using System;
using System.Linq;

// Token: 0x02000390 RID: 912
public class FleetCancelSpinStarboardCommand : CancelFleetSpinCommand
{
	// Token: 0x060010A6 RID: 4262 RVA: 0x00054B61 File Offset: 0x00052D61
	public override int IconPosition()
	{
		return 17;
	}

	// Token: 0x060010A7 RID: 4263 RVA: 0x00054B65 File Offset: 0x00052D65
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.CancelSpinStarboard;
	}

	// Token: 0x060010A8 RID: 4264 RVA: 0x00054B69 File Offset: 0x00052D69
	public override CombatManeuver CancelManeuver()
	{
		return CombatManeuver.SpinStarboard;
	}

	// Token: 0x060010A9 RID: 4265 RVA: 0x00054B6D File Offset: 0x00052D6D
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(CancelSpinStarboardCommand)).GetTemplate();
	}
}
