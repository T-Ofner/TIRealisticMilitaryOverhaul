using System;
using System.Collections.Generic;

// Token: 0x0200011B RID: 283
public abstract class TIFleetCondition_Numeric : TIFleetCondition
{
	// Token: 0x1700008C RID: 140
	// (get) Token: 0x06000465 RID: 1125 RVA: 0x00014F44 File Offset: 0x00013144
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}
}
