using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200012A RID: 298
	public abstract class MonoKernel : MonoBehaviour
	{
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x00011612 File Offset: 0x0000F812
		protected bool IsDestroyed
		{
			get
			{
				return this._isDestroyed;
			}
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0001161A File Offset: 0x0000F81A
		public virtual void Start()
		{
			this.Initialize();
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00011622 File Offset: 0x0000F822
		public void Initialize()
		{
			if (!this._hasInitialized)
			{
				this._hasInitialized = true;
				this._initializableManager.Initialize();
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0001163E File Offset: 0x0000F83E
		public virtual void Update()
		{
			if (this._tickableManager != null)
			{
				this._tickableManager.Update();
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00011653 File Offset: 0x0000F853
		public virtual void FixedUpdate()
		{
			if (this._tickableManager != null)
			{
				this._tickableManager.FixedUpdate();
			}
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00011668 File Offset: 0x0000F868
		public virtual void LateUpdate()
		{
			if (this._tickableManager != null)
			{
				this._tickableManager.LateUpdate();
			}
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0001167D File Offset: 0x0000F87D
		public virtual void OnDestroy()
		{
			if (this._disposablesManager != null)
			{
				Assert.That(!this._isDestroyed);
				this._isDestroyed = true;
				this._disposablesManager.Dispose();
				this._disposablesManager.LateDispose();
			}
		}

		// Token: 0x04000194 RID: 404
		[InjectLocal]
		private TickableManager _tickableManager;

		// Token: 0x04000195 RID: 405
		[InjectLocal]
		private InitializableManager _initializableManager;

		// Token: 0x04000196 RID: 406
		[InjectLocal]
		private DisposableManager _disposablesManager;

		// Token: 0x04000197 RID: 407
		private bool _hasInitialized;

		// Token: 0x04000198 RID: 408
		private bool _isDestroyed;
	}
}
