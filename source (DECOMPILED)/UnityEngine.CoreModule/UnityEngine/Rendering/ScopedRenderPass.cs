using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003D0 RID: 976
	public struct ScopedRenderPass : IDisposable
	{
		// Token: 0x060020FC RID: 8444 RVA: 0x00037B61 File Offset: 0x00035D61
		internal ScopedRenderPass(ScriptableRenderContext context)
		{
			this.m_Context = context;
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x00037B6C File Offset: 0x00035D6C
		public void Dispose()
		{
			try
			{
				this.m_Context.EndRenderPass();
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException("The ScopedRenderPass instance is not valid. This can happen if it was constructed using the default constructor.", ex);
			}
		}

		// Token: 0x04000C41 RID: 3137
		private ScriptableRenderContext m_Context;
	}
}
