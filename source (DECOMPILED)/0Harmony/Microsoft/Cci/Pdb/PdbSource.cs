using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000425 RID: 1061
	internal class PdbSource
	{
		// Token: 0x06001698 RID: 5784 RVA: 0x00047AE1 File Offset: 0x00045CE1
		internal PdbSource(string name, Guid doctype, Guid language, Guid vendor, Guid checksumAlgorithm, byte[] checksum)
		{
			this.name = name;
			this.doctype = doctype;
			this.language = language;
			this.vendor = vendor;
			this.checksumAlgorithm = checksumAlgorithm;
			this.checksum = checksum;
		}

		// Token: 0x04000FAA RID: 4010
		internal string name;

		// Token: 0x04000FAB RID: 4011
		internal Guid doctype;

		// Token: 0x04000FAC RID: 4012
		internal Guid language;

		// Token: 0x04000FAD RID: 4013
		internal Guid vendor;

		// Token: 0x04000FAE RID: 4014
		internal Guid checksumAlgorithm;

		// Token: 0x04000FAF RID: 4015
		internal byte[] checksum;
	}
}
