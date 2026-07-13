using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000807 RID: 2055
	[ComVisible(true)]
	[Serializable]
	public class Header
	{
		// Token: 0x0600524B RID: 21067 RVA: 0x00122E41 File Offset: 0x00121041
		public Header(string _Name, object _Value)
			: this(_Name, _Value, true)
		{
		}

		// Token: 0x0600524C RID: 21068 RVA: 0x00122E4C File Offset: 0x0012104C
		public Header(string _Name, object _Value, bool _MustUnderstand)
			: this(_Name, _Value, _MustUnderstand, null)
		{
		}

		// Token: 0x0600524D RID: 21069 RVA: 0x00122E58 File Offset: 0x00121058
		public Header(string _Name, object _Value, bool _MustUnderstand, string _HeaderNamespace)
		{
			this.Name = _Name;
			this.Value = _Value;
			this.MustUnderstand = _MustUnderstand;
			this.HeaderNamespace = _HeaderNamespace;
		}

		// Token: 0x04002B08 RID: 11016
		public string HeaderNamespace;

		// Token: 0x04002B09 RID: 11017
		public bool MustUnderstand;

		// Token: 0x04002B0A RID: 11018
		public string Name;

		// Token: 0x04002B0B RID: 11019
		public object Value;
	}
}
