using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000421 RID: 1057
	internal class PdbLines
	{
		// Token: 0x0600168E RID: 5774 RVA: 0x0004771C File Offset: 0x0004591C
		internal PdbLines(PdbSource file, uint count)
		{
			this.file = file;
			this.lines = new PdbLine[count];
		}

		// Token: 0x04000F9B RID: 3995
		internal PdbSource file;

		// Token: 0x04000F9C RID: 3996
		internal PdbLine[] lines;
	}
}
