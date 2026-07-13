using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000133 RID: 307
	public class TickableManager
	{
		// Token: 0x06000698 RID: 1688 RVA: 0x00011AFA File Offset: 0x0000FCFA
		[Inject]
		public TickableManager()
		{
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x00011B23 File Offset: 0x0000FD23
		public IEnumerable<ITickable> Tickables
		{
			get
			{
				return this._tickables;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x00011B2B File Offset: 0x0000FD2B
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x00011B33 File Offset: 0x0000FD33
		public bool IsPaused
		{
			get
			{
				return this._isPaused;
			}
			set
			{
				this._isPaused = value;
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00011B3C File Offset: 0x0000FD3C
		[Inject]
		public void Initialize()
		{
			this.InitTickables();
			this.InitFixedTickables();
			this.InitLateTickables();
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00011B50 File Offset: 0x0000FD50
		private void InitFixedTickables()
		{
			foreach (Type type in this._fixedPriorities.Select<ValuePair<Type, int>, Type>((ValuePair<Type, int> x) => x.First))
			{
				Assert.That(type.DerivesFrom<IFixedTickable>(), "Expected type '{0}' to drive from IFixedTickable while checking priorities in TickableHandler", type);
			}
			using (List<IFixedTickable>.Enumerator enumerator2 = this._fixedTickables.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					IFixedTickable tickable = enumerator2.Current;
					List<int> list = (from x in this._fixedPriorities
						where tickable.GetType().DerivesFromOrEqual(x.First)
						select x.Second).ToList<int>();
					int num = (list.IsEmpty<int>() ? 0 : list.Distinct<int>().Single<int>());
					this._fixedUpdater.AddTask(tickable, num);
				}
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00011C88 File Offset: 0x0000FE88
		private void InitTickables()
		{
			foreach (Type type in this._priorities.Select<ValuePair<Type, int>, Type>((ValuePair<Type, int> x) => x.First))
			{
				Assert.That(type.DerivesFrom<ITickable>(), "Expected type '{0}' to drive from ITickable while checking priorities in TickableHandler", type);
			}
			using (List<ITickable>.Enumerator enumerator2 = this._tickables.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					ITickable tickable = enumerator2.Current;
					List<int> list = (from x in this._priorities
						where tickable.GetType().DerivesFromOrEqual(x.First)
						select x.Second).ToList<int>();
					int num = (list.IsEmpty<int>() ? 0 : list.Distinct<int>().Single<int>());
					this._updater.AddTask(tickable, num);
				}
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00011DC0 File Offset: 0x0000FFC0
		private void InitLateTickables()
		{
			foreach (Type type in this._latePriorities.Select<ValuePair<Type, int>, Type>((ValuePair<Type, int> x) => x.First))
			{
				Assert.That(type.DerivesFrom<ILateTickable>(), "Expected type '{0}' to drive from ILateTickable while checking priorities in TickableHandler", type);
			}
			using (List<ILateTickable>.Enumerator enumerator2 = this._lateTickables.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					ILateTickable tickable = enumerator2.Current;
					List<int> list = (from x in this._latePriorities
						where tickable.GetType().DerivesFromOrEqual(x.First)
						select x.Second).ToList<int>();
					int num = (list.IsEmpty<int>() ? 0 : list.Distinct<int>().Single<int>());
					this._lateUpdater.AddTask(tickable, num);
				}
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00011EF8 File Offset: 0x000100F8
		public void Add(ITickable tickable, int priority)
		{
			this._updater.AddTask(tickable, priority);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00011F07 File Offset: 0x00010107
		public void Add(ITickable tickable)
		{
			this.Add(tickable, 0);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00011F11 File Offset: 0x00010111
		public void AddLate(ILateTickable tickable, int priority)
		{
			this._lateUpdater.AddTask(tickable, priority);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00011F20 File Offset: 0x00010120
		public void AddLate(ILateTickable tickable)
		{
			this.AddLate(tickable, 0);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00011F2A File Offset: 0x0001012A
		public void AddFixed(IFixedTickable tickable, int priority)
		{
			this._fixedUpdater.AddTask(tickable, priority);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00011F39 File Offset: 0x00010139
		public void AddFixed(IFixedTickable tickable)
		{
			this._fixedUpdater.AddTask(tickable, 0);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00011F48 File Offset: 0x00010148
		public void Remove(ITickable tickable)
		{
			this._updater.RemoveTask(tickable);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00011F56 File Offset: 0x00010156
		public void RemoveLate(ILateTickable tickable)
		{
			this._lateUpdater.RemoveTask(tickable);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00011F64 File Offset: 0x00010164
		public void RemoveFixed(IFixedTickable tickable)
		{
			this._fixedUpdater.RemoveTask(tickable);
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00011F72 File Offset: 0x00010172
		public void Update()
		{
			if (this._isPaused)
			{
				return;
			}
			this._updater.OnFrameStart();
			this._updater.UpdateAll();
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00011F93 File Offset: 0x00010193
		public void FixedUpdate()
		{
			if (this._isPaused)
			{
				return;
			}
			this._fixedUpdater.OnFrameStart();
			this._fixedUpdater.UpdateAll();
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00011FB4 File Offset: 0x000101B4
		public void LateUpdate()
		{
			if (this._isPaused)
			{
				return;
			}
			this._lateUpdater.OnFrameStart();
			this._lateUpdater.UpdateAll();
		}

		// Token: 0x0400019E RID: 414
		[Inject(Optional = true, Source = InjectSources.Local)]
		private readonly List<ITickable> _tickables;

		// Token: 0x0400019F RID: 415
		[Inject(Optional = true, Source = InjectSources.Local)]
		private readonly List<IFixedTickable> _fixedTickables;

		// Token: 0x040001A0 RID: 416
		[Inject(Optional = true, Source = InjectSources.Local)]
		private readonly List<ILateTickable> _lateTickables;

		// Token: 0x040001A1 RID: 417
		[Inject(Optional = true, Source = InjectSources.Local)]
		private readonly List<ValuePair<Type, int>> _priorities;

		// Token: 0x040001A2 RID: 418
		[Inject(Optional = true, Id = "Fixed", Source = InjectSources.Local)]
		private readonly List<ValuePair<Type, int>> _fixedPriorities;

		// Token: 0x040001A3 RID: 419
		[Inject(Optional = true, Id = "Late", Source = InjectSources.Local)]
		private readonly List<ValuePair<Type, int>> _latePriorities;

		// Token: 0x040001A4 RID: 420
		private readonly TickablesTaskUpdater _updater = new TickablesTaskUpdater();

		// Token: 0x040001A5 RID: 421
		private readonly FixedTickablesTaskUpdater _fixedUpdater = new FixedTickablesTaskUpdater();

		// Token: 0x040001A6 RID: 422
		private readonly LateTickablesTaskUpdater _lateUpdater = new LateTickablesTaskUpdater();

		// Token: 0x040001A7 RID: 423
		private bool _isPaused;
	}
}
