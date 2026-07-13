using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000127 RID: 295
	public class InitializableManager
	{
		// Token: 0x06000668 RID: 1640 RVA: 0x00011430 File Offset: 0x0000F630
		[Inject]
		public InitializableManager([Inject(Optional = true, Source = InjectSources.Local)] List<IInitializable> initializables, [Inject(Optional = true, Source = InjectSources.Local)] List<ValuePair<Type, int>> priorities)
		{
			this._initializables = new List<InitializableManager.InitializableInfo>();
			for (int i = 0; i < initializables.Count; i++)
			{
				IInitializable initializable = initializables[i];
				List<int> list = (from x in priorities
					where initializable.GetType().DerivesFromOrEqual(x.First)
					select x.Second).ToList<int>();
				int num = (list.IsEmpty<int>() ? 0 : list.Distinct<int>().Single<int>());
				this._initializables.Add(new InitializableManager.InitializableInfo(initializable, num));
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x000114E4 File Offset: 0x0000F6E4
		public void Initialize()
		{
			Assert.That(!this._hasInitialized);
			this._hasInitialized = true;
			this._initializables = this._initializables.OrderBy<InitializableManager.InitializableInfo, int>((InitializableManager.InitializableInfo x) => x.Priority).ToList<InitializableManager.InitializableInfo>();
			foreach (InitializableManager.InitializableInfo initializableInfo in this._initializables)
			{
				try
				{
					initializableInfo.Initializable.Initialize();
				}
				catch (Exception ex)
				{
					throw Assert.CreateException(ex, "Error occurred while initializing IInitializable with type '{0}'", new object[] { initializableInfo.Initializable.GetType() });
				}
			}
		}

		// Token: 0x0400018F RID: 399
		private List<InitializableManager.InitializableInfo> _initializables;

		// Token: 0x04000190 RID: 400
		private bool _hasInitialized;

		// Token: 0x02000280 RID: 640
		private class InitializableInfo
		{
			// Token: 0x06000BB0 RID: 2992 RVA: 0x0001DD90 File Offset: 0x0001BF90
			public InitializableInfo(IInitializable initializable, int priority)
			{
				this.Initializable = initializable;
				this.Priority = priority;
			}

			// Token: 0x04000521 RID: 1313
			public IInitializable Initializable;

			// Token: 0x04000522 RID: 1314
			public int Priority;
		}
	}
}
