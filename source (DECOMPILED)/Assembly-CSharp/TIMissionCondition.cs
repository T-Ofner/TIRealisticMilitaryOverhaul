using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000180 RID: 384
public abstract class TIMissionCondition
{
	// Token: 0x060005CA RID: 1482
	public abstract string CanTarget(TICouncilorState councilor, TIGameState possibleTarget);

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x060005CB RID: 1483 RVA: 0x0001B16E File Offset: 0x0001936E
	public virtual List<string> feedback
	{
		get
		{
			return new List<string> { base.GetType().Name };
		}
	}

	// Token: 0x040005F8 RID: 1528
	public const string pass = "_Pass";

	// Token: 0x040005F9 RID: 1529
	public const string fail = "_Fail";
}
