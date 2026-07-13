using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200090A RID: 2314
	[ComVisible(true)]
	[Serializable]
	public sealed class UnknownWrapper
	{
		// Token: 0x060055CF RID: 21967 RVA: 0x001295B7 File Offset: 0x001277B7
		public UnknownWrapper(object obj)
		{
			this.m_WrappedObject = obj;
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x060055D0 RID: 21968 RVA: 0x001295C6 File Offset: 0x001277C6
		public object WrappedObject
		{
			get
			{
				return this.m_WrappedObject;
			}
		}

		// Token: 0x04002D86 RID: 11654
		private object m_WrappedObject;
	}
}
