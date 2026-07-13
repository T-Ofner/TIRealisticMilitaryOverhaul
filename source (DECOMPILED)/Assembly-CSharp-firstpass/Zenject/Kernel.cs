using System;
using System.Diagnostics;

namespace Zenject
{
	// Token: 0x02000129 RID: 297
	[DebuggerStepThrough]
	public class Kernel : IInitializable, IDisposable, ITickable, ILateTickable, IFixedTickable, ILateDisposable
	{
		// Token: 0x0600066B RID: 1643 RVA: 0x000115BC File Offset: 0x0000F7BC
		public virtual void Initialize()
		{
			this._initializableManager.Initialize();
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x000115C9 File Offset: 0x0000F7C9
		public virtual void Dispose()
		{
			this._disposablesManager.Dispose();
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x000115D6 File Offset: 0x0000F7D6
		public virtual void LateDispose()
		{
			this._disposablesManager.LateDispose();
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x000115E3 File Offset: 0x0000F7E3
		public virtual void Tick()
		{
			this._tickableManager.Update();
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x000115F0 File Offset: 0x0000F7F0
		public virtual void LateTick()
		{
			this._tickableManager.LateUpdate();
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x000115FD File Offset: 0x0000F7FD
		public virtual void FixedTick()
		{
			this._tickableManager.FixedUpdate();
		}

		// Token: 0x04000191 RID: 401
		[InjectLocal]
		private TickableManager _tickableManager;

		// Token: 0x04000192 RID: 402
		[InjectLocal]
		private InitializableManager _initializableManager;

		// Token: 0x04000193 RID: 403
		[InjectLocal]
		private DisposableManager _disposablesManager;
	}
}
