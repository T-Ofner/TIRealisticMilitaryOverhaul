using System;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000429 RID: 1065
	public abstract class ScriptableRuntimeReflectionSystem : IScriptableRuntimeReflectionSystem, IDisposable
	{
		// Token: 0x06002468 RID: 9320 RVA: 0x0003D570 File Offset: 0x0003B770
		public virtual bool TickRealtimeProbes()
		{
			return false;
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x00004097 File Offset: 0x00002297
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x0003D583 File Offset: 0x0003B783
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}
	}
}
