using System;

// Token: 0x0200030C RID: 780
public abstract class FoundAlienSurveillanceHab : FoundPlatformFromFleetOperation
{
	// Token: 0x06000CA4 RID: 3236 RVA: 0x00040D3A File Offset: 0x0003EF3A
	public override bool DestroyShipOnExecute()
	{
		return true;
	}

	// Token: 0x06000CA5 RID: 3237 RVA: 0x00040D3D File Offset: 0x0003EF3D
	public override bool isAlien()
	{
		return true;
	}
}
