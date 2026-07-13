using System;
using System.Collections.Generic;

// Token: 0x02000037 RID: 55
public abstract class TINationCondition_Numeric_NoSymbol : TINationCondition
{
	// Token: 0x1700002C RID: 44
	// (get) Token: 0x06000209 RID: 521 RVA: 0x0000FF05 File Offset: 0x0000E105
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}
}
