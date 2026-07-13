using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000124 RID: 292
	public class DisposableManager : IDisposable
	{
		// Token: 0x0600065D RID: 1629 RVA: 0x00010EF0 File Offset: 0x0000F0F0
		[Inject]
		public DisposableManager([Inject(Optional = true, Source = InjectSources.Local)] List<IDisposable> disposables, [Inject(Optional = true, Source = InjectSources.Local)] List<ValuePair<Type, int>> priorities, [Inject(Optional = true, Source = InjectSources.Local)] List<ILateDisposable> lateDisposables, [Inject(Id = "Late", Optional = true, Source = InjectSources.Local)] List<ValuePair<Type, int>> latePriorities)
		{
			using (List<IDisposable>.Enumerator enumerator = disposables.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IDisposable disposable = enumerator.Current;
					List<int> list = (from x in priorities
						where disposable.GetType().DerivesFromOrEqual(x.First)
						select x.Second).ToList<int>();
					int num = (list.IsEmpty<int>() ? 0 : list.Distinct<int>().Single<int>());
					this._disposables.Add(new DisposableManager.DisposableInfo(disposable, num));
				}
			}
			using (List<ILateDisposable>.Enumerator enumerator2 = lateDisposables.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					ILateDisposable lateDisposable = enumerator2.Current;
					List<int> list2 = (from x in latePriorities
						where lateDisposable.GetType().DerivesFromOrEqual(x.First)
						select x.Second).ToList<int>();
					int num2 = (list2.IsEmpty<int>() ? 0 : list2.Distinct<int>().Single<int>());
					this._lateDisposables.Add(new DisposableManager.LateDisposableInfo(lateDisposable, num2));
				}
			}
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00011088 File Offset: 0x0000F288
		public void Add(IDisposable disposable)
		{
			this.Add(disposable, 0);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00011092 File Offset: 0x0000F292
		public void Add(IDisposable disposable, int priority)
		{
			this._disposables.Add(new DisposableManager.DisposableInfo(disposable, priority));
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x000110A8 File Offset: 0x0000F2A8
		public void Remove(IDisposable disposable)
		{
			this._disposables.RemoveWithConfirm(this._disposables.Where<DisposableManager.DisposableInfo>((DisposableManager.DisposableInfo x) => x.Disposable == disposable).Single<DisposableManager.DisposableInfo>());
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x000110EC File Offset: 0x0000F2EC
		public void LateDispose()
		{
			Assert.That(!this._lateDisposed, "Tried to late dispose DisposableManager twice!");
			this._lateDisposed = true;
			foreach (DisposableManager.LateDisposableInfo lateDisposableInfo in this._lateDisposables.OrderBy<DisposableManager.LateDisposableInfo, int>((DisposableManager.LateDisposableInfo x) => x.Priority).Reverse<DisposableManager.LateDisposableInfo>().ToList<DisposableManager.LateDisposableInfo>())
			{
				try
				{
					lateDisposableInfo.LateDisposable.LateDispose();
				}
				catch (Exception ex)
				{
					throw Assert.CreateException(ex, "Error occurred while late disposing ILateDisposable with type '{0}'", new object[] { lateDisposableInfo.LateDisposable.GetType() });
				}
			}
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x000111B8 File Offset: 0x0000F3B8
		public void Dispose()
		{
			Assert.That(!this._disposed, "Tried to dispose DisposableManager twice!");
			this._disposed = true;
			foreach (DisposableManager.DisposableInfo disposableInfo in this._disposables.OrderBy<DisposableManager.DisposableInfo, int>((DisposableManager.DisposableInfo x) => x.Priority).Reverse<DisposableManager.DisposableInfo>().ToList<DisposableManager.DisposableInfo>())
			{
				try
				{
					disposableInfo.Disposable.Dispose();
				}
				catch (Exception ex)
				{
					throw Assert.CreateException(ex, "Error occurred while disposing IDisposable with type '{0}'", new object[] { disposableInfo.Disposable.GetType() });
				}
			}
		}

		// Token: 0x04000189 RID: 393
		private readonly List<DisposableManager.DisposableInfo> _disposables = new List<DisposableManager.DisposableInfo>();

		// Token: 0x0400018A RID: 394
		private readonly List<DisposableManager.LateDisposableInfo> _lateDisposables = new List<DisposableManager.LateDisposableInfo>();

		// Token: 0x0400018B RID: 395
		private bool _disposed;

		// Token: 0x0400018C RID: 396
		private bool _lateDisposed;

		// Token: 0x02000277 RID: 631
		private class DisposableInfo
		{
			// Token: 0x06000B9B RID: 2971 RVA: 0x0001DC7E File Offset: 0x0001BE7E
			public DisposableInfo(IDisposable disposable, int priority)
			{
				this.Disposable = disposable;
				this.Priority = priority;
			}

			// Token: 0x0400050F RID: 1295
			public IDisposable Disposable;

			// Token: 0x04000510 RID: 1296
			public int Priority;
		}

		// Token: 0x02000278 RID: 632
		private class LateDisposableInfo
		{
			// Token: 0x06000B9C RID: 2972 RVA: 0x0001DC94 File Offset: 0x0001BE94
			public LateDisposableInfo(ILateDisposable lateDisposable, int priority)
			{
				this.LateDisposable = lateDisposable;
				this.Priority = priority;
			}

			// Token: 0x04000511 RID: 1297
			public ILateDisposable LateDisposable;

			// Token: 0x04000512 RID: 1298
			public int Priority;
		}
	}
}
