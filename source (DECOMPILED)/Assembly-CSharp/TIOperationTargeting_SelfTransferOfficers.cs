using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002DF RID: 735
public class TIOperationTargeting_SelfTransferOfficers : TIOperationTargeting
{
	// Token: 0x06000AFE RID: 2814 RVA: 0x0003C904 File Offset: 0x0003AB04
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TISpaceFleetState) };
	}

	// Token: 0x06000AFF RID: 2815 RVA: 0x0003C91B File Offset: 0x0003AB1B
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.TransferOfficerManager;
	}

	// Token: 0x06000B00 RID: 2816 RVA: 0x0003C91E File Offset: 0x0003AB1E
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			GameControl.eventManager.TriggerEvent(new InitiateTransferOfficers(), null, Array.Empty<object>());
		}
	}

	// Token: 0x06000B01 RID: 2817 RVA: 0x0003C944 File Offset: 0x0003AB44
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new EndTransferOfficers(), null, Array.Empty<object>());
		}
	}

	// Token: 0x06000B02 RID: 2818 RVA: 0x0003C969 File Offset: 0x0003AB69
	public override TIGameState GetDefaultTarget()
	{
		return null;
	}
}
