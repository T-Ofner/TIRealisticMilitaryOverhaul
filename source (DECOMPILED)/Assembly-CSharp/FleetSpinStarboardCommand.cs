using System;
using System.Linq;

// Token: 0x0200038D RID: 909
public class FleetSpinStarboardCommand : TIFleetManueverCommandTemplate_Spin
{
	// Token: 0x06001094 RID: 4244 RVA: 0x00054A59 File Offset: 0x00052C59
	public override int IconPosition()
	{
		return 17;
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x00054A5D File Offset: 0x00052C5D
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.SpinStarboard;
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x00054A61 File Offset: 0x00052C61
	public override CombatManeuver OppositeManeuver()
	{
		return CombatManeuver.SpinPort;
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x00054A64 File Offset: 0x00052C64
	public override CombatManeuver CancelManeuver()
	{
		return CombatManeuver.CancelSpinStarboard;
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x00054A68 File Offset: 0x00052C68
	public override CombatManeuver CancelOppositeManeuver()
	{
		return CombatManeuver.CancelSpinPort;
	}

	// Token: 0x06001099 RID: 4249 RVA: 0x00054A6C File Offset: 0x00052C6C
	public override TIShipCommandTemplate GetShipCommandTemplate()
	{
		return ShipCommandsManager.shipCommands.Single<IShipCommand>((IShipCommand x) => x.GetType() == typeof(SpinStarboardCommand)).GetTemplate();
	}
}
