using System;
using System.Linq;

// Token: 0x0200038C RID: 908
public class FleetSpinPortCommand : TIFleetManueverCommandTemplate_Spin
{
	// Token: 0x0600108D RID: 4237 RVA: 0x00054A0E File Offset: 0x00052C0E
	public override int IconPosition()
	{
		return 15;
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x00054A12 File Offset: 0x00052C12
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.SpinPort;
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x00054A15 File Offset: 0x00052C15
	public override CombatManeuver OppositeManeuver()
	{
		return CombatManeuver.SpinStarboard;
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x00054A19 File Offset: 0x00052C19
	public override CombatManeuver CancelManeuver()
	{
		return CombatManeuver.CancelSpinPort;
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x00054A1D File Offset: 0x00052C1D
	public override CombatManeuver CancelOppositeManeuver()
	{
		return CombatManeuver.CancelSpinStarboard;
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x00054A21 File Offset: 0x00052C21
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(SpinPortCommand)).GetTemplate();
	}
}
