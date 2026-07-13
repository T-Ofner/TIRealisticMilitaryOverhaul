using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002DD RID: 733
public class TIOperationTargeting_Ships : TIOperationTargeting
{
	// Token: 0x06000AF2 RID: 2802 RVA: 0x0003C824 File Offset: 0x0003AA24
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TISpaceShipState) };
	}

	// Token: 0x06000AF3 RID: 2803 RVA: 0x0003C83B File Offset: 0x0003AA3B
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.ShipList;
	}

	// Token: 0x06000AF4 RID: 2804 RVA: 0x0003C83E File Offset: 0x0003AA3E
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			GameControl.eventManager.TriggerEvent(new TargetShipsForFleetSplit(), null, Array.Empty<object>());
		}
	}

	// Token: 0x06000AF5 RID: 2805 RVA: 0x0003C864 File Offset: 0x0003AA64
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new DetargetShipForFleetSplit(), null, Array.Empty<object>());
		}
	}

	// Token: 0x06000AF6 RID: 2806 RVA: 0x0003C889 File Offset: 0x0003AA89
	public override TIGameState GetDefaultTarget()
	{
		return null;
	}
}
