using System;
using System.Linq;

// Token: 0x0200038F RID: 911
public class FleetCancelSpinPortCommand : CancelFleetSpinCommand
{
	// Token: 0x060010A1 RID: 4257 RVA: 0x00054B1E File Offset: 0x00052D1E
	public override int IconPosition()
	{
		return 15;
	}

	// Token: 0x060010A2 RID: 4258 RVA: 0x00054B22 File Offset: 0x00052D22
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.CancelSpinPort;
	}

	// Token: 0x060010A3 RID: 4259 RVA: 0x00054B26 File Offset: 0x00052D26
	public override CombatManeuver CancelManeuver()
	{
		return CombatManeuver.SpinPort;
	}

	// Token: 0x060010A4 RID: 4260 RVA: 0x00054B29 File Offset: 0x00052D29
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(CancelSpinPortCommand)).GetTemplate();
	}
}
