using System;
using System.Collections.Generic;

// Token: 0x0200012D RID: 301
public abstract class TIOfficerCondition_Numeric : TIOfficerCondition
{
	// Token: 0x17000092 RID: 146
	// (get) Token: 0x06000493 RID: 1171 RVA: 0x00015487 File Offset: 0x00013687
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}
}
