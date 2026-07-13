using System;
using System.Collections.Generic;

// Token: 0x0200006A RID: 106
public abstract class TIRegionCondition_Numeric_Symbol : TIRegionCondition
{
	// Token: 0x17000040 RID: 64
	// (get) Token: 0x0600028D RID: 653 RVA: 0x00010F15 File Offset: 0x0000F115
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1)
			{
				this.symbolResource,
				base.GetNumericComparisonString(false)
			};
		}
	}
}
