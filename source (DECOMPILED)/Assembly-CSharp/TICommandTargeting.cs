using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000355 RID: 853
public abstract class TICommandTargeting : TITargeting
{
	// Token: 0x06000F03 RID: 3843
	public abstract void Initialize(TISpaceShipState ship, IShipCommandWithTarget command);

	// Token: 0x06000F04 RID: 3844
	public abstract void Initialize(List<TISpaceShipState> ships, IFleetCommandWithTarget command);
}
