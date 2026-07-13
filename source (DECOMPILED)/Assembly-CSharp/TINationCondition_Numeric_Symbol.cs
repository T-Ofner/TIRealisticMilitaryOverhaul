using System;
using System.Collections.Generic;

// Token: 0x02000036 RID: 54
public abstract class TINationCondition_Numeric_Symbol : TINationCondition
{
	// Token: 0x06000206 RID: 518 RVA: 0x0000FED5 File Offset: 0x0000E0D5
	public override string GetDescriptionPath()
	{
		return "TINationCondition_Generic";
	}

	// Token: 0x1700002B RID: 43
	// (get) Token: 0x06000207 RID: 519 RVA: 0x0000FEDC File Offset: 0x0000E0DC
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				this.symbolResource,
				base.GetNumericComparisonString(false)
			};
		}
	}
}
