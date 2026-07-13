using System;
using System.Collections.Generic;

// Token: 0x02000069 RID: 105
public abstract class TIRegionCondition_Numeric_NoSymbol : TIRegionCondition
{
	// Token: 0x1700003F RID: 63
	// (get) Token: 0x0600028B RID: 651 RVA: 0x00010EF8 File Offset: 0x0000F0F8
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}
}
