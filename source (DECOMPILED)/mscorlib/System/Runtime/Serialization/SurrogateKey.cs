using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020006F6 RID: 1782
	[Serializable]
	internal class SurrogateKey
	{
		// Token: 0x06004B15 RID: 19221 RVA: 0x0010C981 File Offset: 0x0010AB81
		internal SurrogateKey(Type type, StreamingContext context)
		{
			this.m_type = type;
			this.m_context = context;
		}

		// Token: 0x06004B16 RID: 19222 RVA: 0x0010C997 File Offset: 0x0010AB97
		public override int GetHashCode()
		{
			return this.m_type.GetHashCode();
		}

		// Token: 0x04002734 RID: 10036
		internal Type m_type;

		// Token: 0x04002735 RID: 10037
		internal StreamingContext m_context;
	}
}
