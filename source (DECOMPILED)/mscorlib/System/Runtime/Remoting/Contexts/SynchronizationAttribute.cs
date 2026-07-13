using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Threading;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x0200078D RID: 1933
	[AttributeUsage(AttributeTargets.Class)]
	[ComVisible(true)]
	[Serializable]
	public class SynchronizationAttribute : ContextAttribute, IContributeClientContextSink, IContributeServerContextSink
	{
		// Token: 0x06004F3C RID: 20284 RVA: 0x0011D83C File Offset: 0x0011BA3C
		public SynchronizationAttribute()
			: this(8, false)
		{
		}

		// Token: 0x06004F3D RID: 20285 RVA: 0x0011D846 File Offset: 0x0011BA46
		public SynchronizationAttribute(bool reEntrant)
			: this(8, reEntrant)
		{
		}

		// Token: 0x06004F3E RID: 20286 RVA: 0x0011D850 File Offset: 0x0011BA50
		public SynchronizationAttribute(int flag)
			: this(flag, false)
		{
		}

		// Token: 0x06004F3F RID: 20287 RVA: 0x0011D85C File Offset: 0x0011BA5C
		public SynchronizationAttribute(int flag, bool reEntrant)
			: base("Synchronization")
		{
			if (flag != 1 && flag != 4 && flag != 8 && flag != 2)
			{
				throw new ArgumentException("flag");
			}
			this._bReEntrant = reEntrant;
			this._flavor = flag;
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06004F40 RID: 20288 RVA: 0x0011D8A9 File Offset: 0x0011BAA9
		public virtual bool IsReEntrant
		{
			get
			{
				return this._bReEntrant;
			}
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06004F41 RID: 20289 RVA: 0x0011D8B1 File Offset: 0x0011BAB1
		// (set) Token: 0x06004F42 RID: 20290 RVA: 0x0011D8BC File Offset: 0x0011BABC
		public virtual bool Locked
		{
			get
			{
				return this._lockCount > 0;
			}
			set
			{
				SynchronizationAttribute synchronizationAttribute;
				if (value)
				{
					this.AcquireLock();
					synchronizationAttribute = this;
					lock (synchronizationAttribute)
					{
						if (this._lockCount > 1)
						{
							this.ReleaseLock();
						}
						return;
					}
				}
				synchronizationAttribute = this;
				lock (synchronizationAttribute)
				{
					while (this._lockCount > 0 && this._ownerThread == Thread.CurrentThread)
					{
						this.ReleaseLock();
					}
				}
			}
		}

		// Token: 0x06004F43 RID: 20291 RVA: 0x0011D94C File Offset: 0x0011BB4C
		internal void AcquireLock()
		{
			this._mutex.WaitOne();
			lock (this)
			{
				this._ownerThread = Thread.CurrentThread;
				this._lockCount++;
			}
		}

		// Token: 0x06004F44 RID: 20292 RVA: 0x0011D9A8 File Offset: 0x0011BBA8
		internal void ReleaseLock()
		{
			lock (this)
			{
				if (this._lockCount > 0 && this._ownerThread == Thread.CurrentThread)
				{
					this._lockCount--;
					this._mutex.ReleaseMutex();
					if (this._lockCount == 0)
					{
						this._ownerThread = null;
					}
				}
			}
		}

		// Token: 0x06004F45 RID: 20293 RVA: 0x0011DA1C File Offset: 0x0011BC1C
		[ComVisible(true)]
		[SecurityCritical]
		public override void GetPropertiesForNewContext(IConstructionCallMessage ctorMsg)
		{
			if (this._flavor != 1)
			{
				ctorMsg.ContextProperties.Add(this);
			}
		}

		// Token: 0x06004F46 RID: 20294 RVA: 0x0011DA34 File Offset: 0x0011BC34
		[SecurityCritical]
		public virtual IMessageSink GetClientContextSink(IMessageSink nextSink)
		{
			return new SynchronizedClientContextSink(nextSink, this);
		}

		// Token: 0x06004F47 RID: 20295 RVA: 0x0011DA3D File Offset: 0x0011BC3D
		[SecurityCritical]
		public virtual IMessageSink GetServerContextSink(IMessageSink nextSink)
		{
			return new SynchronizedServerContextSink(nextSink, this);
		}

		// Token: 0x06004F48 RID: 20296 RVA: 0x0011DA48 File Offset: 0x0011BC48
		[SecurityCritical]
		[ComVisible(true)]
		public override bool IsContextOK(Context ctx, IConstructionCallMessage msg)
		{
			SynchronizationAttribute synchronizationAttribute = ctx.GetProperty("Synchronization") as SynchronizationAttribute;
			int flavor = this._flavor;
			switch (flavor)
			{
			case 1:
				return synchronizationAttribute == null;
			case 2:
				return true;
			case 3:
				break;
			case 4:
				return synchronizationAttribute != null;
			default:
				if (flavor == 8)
				{
					return false;
				}
				break;
			}
			return false;
		}

		// Token: 0x06004F49 RID: 20297 RVA: 0x0011DA9C File Offset: 0x0011BC9C
		internal static void ExitContext()
		{
			if (Thread.CurrentContext.IsDefaultContext)
			{
				return;
			}
			SynchronizationAttribute synchronizationAttribute = Thread.CurrentContext.GetProperty("Synchronization") as SynchronizationAttribute;
			if (synchronizationAttribute == null)
			{
				return;
			}
			synchronizationAttribute.Locked = false;
		}

		// Token: 0x06004F4A RID: 20298 RVA: 0x0011DAD8 File Offset: 0x0011BCD8
		internal static void EnterContext()
		{
			if (Thread.CurrentContext.IsDefaultContext)
			{
				return;
			}
			SynchronizationAttribute synchronizationAttribute = Thread.CurrentContext.GetProperty("Synchronization") as SynchronizationAttribute;
			if (synchronizationAttribute == null)
			{
				return;
			}
			synchronizationAttribute.Locked = true;
		}

		// Token: 0x04002A30 RID: 10800
		public const int NOT_SUPPORTED = 1;

		// Token: 0x04002A31 RID: 10801
		public const int SUPPORTED = 2;

		// Token: 0x04002A32 RID: 10802
		public const int REQUIRED = 4;

		// Token: 0x04002A33 RID: 10803
		public const int REQUIRES_NEW = 8;

		// Token: 0x04002A34 RID: 10804
		private bool _bReEntrant;

		// Token: 0x04002A35 RID: 10805
		private int _flavor;

		// Token: 0x04002A36 RID: 10806
		[NonSerialized]
		private int _lockCount;

		// Token: 0x04002A37 RID: 10807
		[NonSerialized]
		private Mutex _mutex = new Mutex(false);

		// Token: 0x04002A38 RID: 10808
		[NonSerialized]
		private Thread _ownerThread;
	}
}
