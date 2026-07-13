using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000093 RID: 147
	public abstract class MemoryPoolBase<TContract> : IValidatable, IMemoryPool
	{
		// Token: 0x0600034D RID: 845 RVA: 0x0000927C File Offset: 0x0000747C
		[Inject]
		private void Construct(IFactory<TContract> factory, DiContainer container, MemoryPoolSettings settings)
		{
			this._settings = settings;
			this._factory = factory;
			this._inactiveItems = new Stack<TContract>(settings.InitialSize);
			if (!container.IsValidating)
			{
				for (int i = 0; i < settings.InitialSize; i++)
				{
					this._inactiveItems.Push(this.AllocNew());
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600034E RID: 846 RVA: 0x000092D2 File Offset: 0x000074D2
		public IEnumerable<TContract> InactiveItems
		{
			get
			{
				return this._inactiveItems;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600034F RID: 847 RVA: 0x000092DA File Offset: 0x000074DA
		public int NumTotal
		{
			get
			{
				return this.NumInactive + this.NumActive;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000350 RID: 848 RVA: 0x000092E9 File Offset: 0x000074E9
		public int NumInactive
		{
			get
			{
				return this._inactiveItems.Count;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000351 RID: 849 RVA: 0x000092F6 File Offset: 0x000074F6
		public int NumActive
		{
			get
			{
				return this._activeCount;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000352 RID: 850 RVA: 0x000092FE File Offset: 0x000074FE
		public Type ItemType
		{
			get
			{
				return typeof(TContract);
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000930C File Offset: 0x0000750C
		public void Despawn(TContract item)
		{
			if (this._inactiveItems.Contains(item))
			{
				throw Assert.CreateException("Tried to return an item to pool {0} twice", new object[] { base.GetType() });
			}
			this._activeCount--;
			this._inactiveItems.Push(item);
			this.OnDespawned(item);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00009364 File Offset: 0x00007564
		private TContract AllocNew()
		{
			TContract tcontract2;
			try
			{
				TContract tcontract = this._factory.Create();
				if (tcontract == null)
				{
					throw Assert.CreateException("Factory '{0}' returned null value when creating via {1}!", new object[]
					{
						this._factory.GetType(),
						base.GetType()
					});
				}
				this.OnCreated(tcontract);
				tcontract2 = tcontract;
			}
			catch (Exception ex)
			{
				throw new ZenjectException("Error during construction of type '{0}' via {1}.Create method!".Fmt(new object[]
				{
					typeof(TContract),
					base.GetType().Name()
				}), ex);
			}
			return tcontract2;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x000093FC File Offset: 0x000075FC
		void IValidatable.Validate()
		{
			try
			{
				this._factory.Create();
			}
			catch (Exception ex)
			{
				throw new ZenjectException("Validation for factory '{0}' failed".Fmt(new object[] { base.GetType() }), ex);
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00009448 File Offset: 0x00007648
		protected TContract GetInternal()
		{
			if (this._inactiveItems.Count == 0)
			{
				this.ExpandPool();
				Assert.That(!this._inactiveItems.IsEmpty<TContract>());
			}
			TContract tcontract = this._inactiveItems.Pop();
			this._activeCount++;
			this.OnSpawned(tcontract);
			return tcontract;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000094A0 File Offset: 0x000076A0
		public void ExpandPoolBy(int additionalSize)
		{
			if (this._settings.ExpandMethod == PoolExpandMethods.Fixed)
			{
				throw new PoolExceededFixedSizeException("Pool factory '{0}' exceeded its max size of '{1}'!".Fmt(new object[]
				{
					base.GetType(),
					this.NumTotal
				}));
			}
			for (int i = 0; i < additionalSize; i++)
			{
				this._inactiveItems.Push(this.AllocNew());
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00009508 File Offset: 0x00007708
		private void ExpandPool()
		{
			switch (this._settings.ExpandMethod)
			{
			case PoolExpandMethods.OneAtATime:
				this._inactiveItems.Push(this.AllocNew());
				return;
			case PoolExpandMethods.Double:
			{
				if (this.NumTotal == 0)
				{
					this._inactiveItems.Push(this.AllocNew());
					return;
				}
				int numTotal = this.NumTotal;
				for (int i = 0; i < numTotal; i++)
				{
					this._inactiveItems.Push(this.AllocNew());
				}
				return;
			}
			case PoolExpandMethods.Fixed:
				throw new PoolExceededFixedSizeException("Pool factory '{0}' exceeded its max size of '{1}'!".Fmt(new object[]
				{
					base.GetType(),
					this.NumTotal
				}));
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x06000359 RID: 857 RVA: 0x000095B8 File Offset: 0x000077B8
		protected virtual void OnDespawned(TContract item)
		{
		}

		// Token: 0x0600035A RID: 858 RVA: 0x000095BA File Offset: 0x000077BA
		protected virtual void OnSpawned(TContract item)
		{
		}

		// Token: 0x0600035B RID: 859 RVA: 0x000095BC File Offset: 0x000077BC
		protected virtual void OnCreated(TContract item)
		{
		}

		// Token: 0x04000071 RID: 113
		private Stack<TContract> _inactiveItems;

		// Token: 0x04000072 RID: 114
		private IFactory<TContract> _factory;

		// Token: 0x04000073 RID: 115
		private MemoryPoolSettings _settings;

		// Token: 0x04000074 RID: 116
		private int _activeCount;
	}
}
