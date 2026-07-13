using System;
using System.Collections.Generic;

// Token: 0x02000120 RID: 288
public abstract class TISpaceShipCondition_Numeric : TISpaceShipCondition
{
	// Token: 0x1700008D RID: 141
	// (get) Token: 0x0600046F RID: 1135 RVA: 0x0001501F File Offset: 0x0001321F
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}
}
