using System;
using System.Collections.Generic;

// Token: 0x02000136 RID: 310
public abstract class TIArmyCondition_Numeric : TIArmyCondition
{
	// Token: 0x17000093 RID: 147
	// (get) Token: 0x060004AA RID: 1194 RVA: 0x000156AB File Offset: 0x000138AB
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { base.GetNumericComparisonString(false) };
		}
	}
}
