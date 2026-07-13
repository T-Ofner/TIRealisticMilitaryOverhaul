using System;

namespace System.Globalization
{
	// Token: 0x02000415 RID: 1045
	internal struct HebrewNumberParsingContext
	{
		// Token: 0x060031C4 RID: 12740 RVA: 0x000B3958 File Offset: 0x000B1B58
		public HebrewNumberParsingContext(int result)
		{
			this.state = HebrewNumber.HS.Start;
			this.result = result;
		}

		// Token: 0x04001A4E RID: 6734
		internal HebrewNumber.HS state;

		// Token: 0x04001A4F RID: 6735
		internal int result;
	}
}
