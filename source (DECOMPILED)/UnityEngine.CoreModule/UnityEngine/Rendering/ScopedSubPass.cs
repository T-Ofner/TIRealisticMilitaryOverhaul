using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003D1 RID: 977
	public struct ScopedSubPass : IDisposable
	{
		// Token: 0x060020FE RID: 8446 RVA: 0x00037BA8 File Offset: 0x00035DA8
		internal ScopedSubPass(ScriptableRenderContext context)
		{
			this.m_Context = context;
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x00037BB4 File Offset: 0x00035DB4
		public void Dispose()
		{
			try
			{
				this.m_Context.EndSubPass();
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException("The ScopedSubPass instance is not valid. This can happen if it was constructed using the default constructor.", ex);
			}
		}

		// Token: 0x04000C42 RID: 3138
		private ScriptableRenderContext m_Context;
	}
}
