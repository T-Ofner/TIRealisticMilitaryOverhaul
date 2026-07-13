using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002DE RID: 734
public class TIOperationTargeting_SelfRefuel : TIOperationTargeting
{
	// Token: 0x06000AF8 RID: 2808 RVA: 0x0003C894 File Offset: 0x0003AA94
	public override List<Type> TargetedGameStates()
	{
		return new List<Type> { typeof(TISpaceFleetState) };
	}

	// Token: 0x06000AF9 RID: 2809 RVA: 0x0003C8AB File Offset: 0x0003AAAB
	public override OperationTargetingUIType UIType()
	{
		return OperationTargetingUIType.RefuelManager;
	}

	// Token: 0x06000AFA RID: 2810 RVA: 0x0003C8AE File Offset: 0x0003AAAE
	public override void Activate(TIGameState forceTarget = null)
	{
		if (!base.activated)
		{
			base.SetActivation(this);
			GameControl.eventManager.TriggerEvent(new InitiateSharePropellant(), null, Array.Empty<object>());
		}
	}

	// Token: 0x06000AFB RID: 2811 RVA: 0x0003C8D4 File Offset: 0x0003AAD4
	public override void Shutdown()
	{
		if (base.activated)
		{
			base.SetShutdown();
			GameControl.eventManager.TriggerEvent(new EndSharePropellant(), null, Array.Empty<object>());
		}
	}

	// Token: 0x06000AFC RID: 2812 RVA: 0x0003C8F9 File Offset: 0x0003AAF9
	public override TIGameState GetDefaultTarget()
	{
		return null;
	}
}
