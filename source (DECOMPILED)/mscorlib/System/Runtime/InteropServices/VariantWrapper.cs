using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200090B RID: 2315
	[Serializable]
	public sealed class VariantWrapper
	{
		// Token: 0x060055D1 RID: 21969 RVA: 0x001295CE File Offset: 0x001277CE
		public VariantWrapper(object obj)
		{
			this.m_WrappedObject = obj;
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x060055D2 RID: 21970 RVA: 0x001295DD File Offset: 0x001277DD
		public object WrappedObject
		{
			get
			{
				return this.m_WrappedObject;
			}
		}

		// Token: 0x04002D87 RID: 11655
		private object m_WrappedObject;
	}
}
