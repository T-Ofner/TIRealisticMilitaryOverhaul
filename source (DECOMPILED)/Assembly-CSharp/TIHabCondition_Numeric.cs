using System;
using System.Collections.Generic;

// Token: 0x020000EC RID: 236
public abstract class TIHabCondition_Numeric : TIHabCondition
{
	// Token: 0x17000084 RID: 132
	// (get) Token: 0x060003FA RID: 1018 RVA: 0x0001403D File Offset: 0x0001223D
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}
}
