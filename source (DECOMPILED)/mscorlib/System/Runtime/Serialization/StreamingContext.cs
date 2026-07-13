using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x020006F3 RID: 1779
	[ComVisible(true)]
	[Serializable]
	public struct StreamingContext
	{
		// Token: 0x06004B08 RID: 19208 RVA: 0x0010C6DC File Offset: 0x0010A8DC
		public StreamingContext(StreamingContextStates state)
		{
			this = new StreamingContext(state, null);
		}

		// Token: 0x06004B09 RID: 19209 RVA: 0x0010C6E6 File Offset: 0x0010A8E6
		public StreamingContext(StreamingContextStates state, object additional)
		{
			this.m_state = state;
			this.m_additionalContext = additional;
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06004B0A RID: 19210 RVA: 0x0010C6F6 File Offset: 0x0010A8F6
		public object Context
		{
			get
			{
				return this.m_additionalContext;
			}
		}

		// Token: 0x06004B0B RID: 19211 RVA: 0x0010C6FE File Offset: 0x0010A8FE
		public override bool Equals(object obj)
		{
			return obj is StreamingContext && (((StreamingContext)obj).m_additionalContext == this.m_additionalContext && ((StreamingContext)obj).m_state == this.m_state);
		}

		// Token: 0x06004B0C RID: 19212 RVA: 0x0010C733 File Offset: 0x0010A933
		public override int GetHashCode()
		{
			return (int)this.m_state;
		}

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06004B0D RID: 19213 RVA: 0x0010C733 File Offset: 0x0010A933
		public StreamingContextStates State
		{
			get
			{
				return this.m_state;
			}
		}

		// Token: 0x04002726 RID: 10022
		internal object m_additionalContext;

		// Token: 0x04002727 RID: 10023
		internal StreamingContextStates m_state;
	}
}
