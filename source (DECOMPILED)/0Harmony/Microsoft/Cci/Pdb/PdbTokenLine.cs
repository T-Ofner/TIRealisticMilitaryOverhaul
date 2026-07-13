using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000426 RID: 1062
	internal class PdbTokenLine
	{
		// Token: 0x06001699 RID: 5785 RVA: 0x00047B16 File Offset: 0x00045D16
		internal PdbTokenLine(uint token, uint file_id, uint line, uint column, uint endLine, uint endColumn)
		{
			this.token = token;
			this.file_id = file_id;
			this.line = line;
			this.column = column;
			this.endLine = endLine;
			this.endColumn = endColumn;
		}

		// Token: 0x04000FB0 RID: 4016
		internal uint token;

		// Token: 0x04000FB1 RID: 4017
		internal uint file_id;

		// Token: 0x04000FB2 RID: 4018
		internal uint line;

		// Token: 0x04000FB3 RID: 4019
		internal uint column;

		// Token: 0x04000FB4 RID: 4020
		internal uint endLine;

		// Token: 0x04000FB5 RID: 4021
		internal uint endColumn;

		// Token: 0x04000FB6 RID: 4022
		internal PdbSource sourceFile;

		// Token: 0x04000FB7 RID: 4023
		internal PdbTokenLine nextLine;
	}
}
