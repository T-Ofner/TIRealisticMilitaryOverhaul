using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Runtime.Remoting.Lifetime;
using System.Runtime.Remoting.Messaging;
using System.Threading;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x0200077A RID: 1914
	[ComVisible(true)]
	[StructLayout(LayoutKind.Sequential)]
	public class Context
	{
		// Token: 0x06004EE5 RID: 20197
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void RegisterContext(Context ctx);

		// Token: 0x06004EE6 RID: 20198
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void ReleaseContext(Context ctx);

		// Token: 0x06004EE7 RID: 20199 RVA: 0x0011CC04 File Offset: 0x0011AE04
		public Context()
		{
			this.domain_id = Thread.GetDomainID();
			this.context_id = Interlocked.Increment(ref Context.global_count);
			Context.RegisterContext(this);
		}

		// Token: 0x06004EE8 RID: 20200 RVA: 0x0011CC30 File Offset: 0x0011AE30
		~Context()
		{
			Context.ReleaseContext(this);
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06004EE9 RID: 20201 RVA: 0x0011CC5C File Offset: 0x0011AE5C
		public static Context DefaultContext
		{
			get
			{
				return AppDomain.InternalGetDefaultContext();
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06004EEA RID: 20202 RVA: 0x0011CC63 File Offset: 0x0011AE63
		public virtual int ContextID
		{
			get
			{
				return this.context_id;
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06004EEB RID: 20203 RVA: 0x0011CC6B File Offset: 0x0011AE6B
		public virtual IContextProperty[] ContextProperties
		{
			get
			{
				if (this.context_properties == null)
				{
					return new IContextProperty[0];
				}
				return this.context_properties.ToArray();
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06004EEC RID: 20204 RVA: 0x0011CC87 File Offset: 0x0011AE87
		internal bool IsDefaultContext
		{
			get
			{
				return this.context_id == 0;
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06004EED RID: 20205 RVA: 0x0011CC92 File Offset: 0x0011AE92
		internal bool NeedsContextSink
		{
			get
			{
				return this.context_id != 0 || (Context.global_dynamic_properties != null && Context.global_dynamic_properties.HasProperties) || (this.context_dynamic_properties != null && this.context_dynamic_properties.HasProperties);
			}
		}

		// Token: 0x06004EEE RID: 20206 RVA: 0x0011CCC6 File Offset: 0x0011AEC6
		public static bool RegisterDynamicProperty(IDynamicProperty prop, ContextBoundObject obj, Context ctx)
		{
			return Context.GetDynamicPropertyCollection(obj, ctx).RegisterDynamicProperty(prop);
		}

		// Token: 0x06004EEF RID: 20207 RVA: 0x0011CCD5 File Offset: 0x0011AED5
		public static bool UnregisterDynamicProperty(string name, ContextBoundObject obj, Context ctx)
		{
			return Context.GetDynamicPropertyCollection(obj, ctx).UnregisterDynamicProperty(name);
		}

		// Token: 0x06004EF0 RID: 20208 RVA: 0x0011CCE4 File Offset: 0x0011AEE4
		private static DynamicPropertyCollection GetDynamicPropertyCollection(ContextBoundObject obj, Context ctx)
		{
			if (ctx == null && obj != null)
			{
				if (RemotingServices.IsTransparentProxy(obj))
				{
					return RemotingServices.GetRealProxy(obj).ObjectIdentity.ClientDynamicProperties;
				}
				return obj.ObjectIdentity.ServerDynamicProperties;
			}
			else
			{
				if (ctx != null && obj == null)
				{
					if (ctx.context_dynamic_properties == null)
					{
						ctx.context_dynamic_properties = new DynamicPropertyCollection();
					}
					return ctx.context_dynamic_properties;
				}
				if (ctx == null && obj == null)
				{
					if (Context.global_dynamic_properties == null)
					{
						Context.global_dynamic_properties = new DynamicPropertyCollection();
					}
					return Context.global_dynamic_properties;
				}
				throw new ArgumentException("Either obj or ctx must be null");
			}
		}

		// Token: 0x06004EF1 RID: 20209 RVA: 0x0011CD63 File Offset: 0x0011AF63
		internal static void NotifyGlobalDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async)
		{
			if (Context.global_dynamic_properties != null && Context.global_dynamic_properties.HasProperties)
			{
				Context.global_dynamic_properties.NotifyMessage(start, req_msg, client_site, async);
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06004EF2 RID: 20210 RVA: 0x0011CD86 File Offset: 0x0011AF86
		internal static bool HasGlobalDynamicSinks
		{
			get
			{
				return Context.global_dynamic_properties != null && Context.global_dynamic_properties.HasProperties;
			}
		}

		// Token: 0x06004EF3 RID: 20211 RVA: 0x0011CD9B File Offset: 0x0011AF9B
		internal void NotifyDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async)
		{
			if (this.context_dynamic_properties != null && this.context_dynamic_properties.HasProperties)
			{
				this.context_dynamic_properties.NotifyMessage(start, req_msg, client_site, async);
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06004EF4 RID: 20212 RVA: 0x0011CDC2 File Offset: 0x0011AFC2
		internal bool HasDynamicSinks
		{
			get
			{
				return this.context_dynamic_properties != null && this.context_dynamic_properties.HasProperties;
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06004EF5 RID: 20213 RVA: 0x0011CDD9 File Offset: 0x0011AFD9
		internal bool HasExitSinks
		{
			get
			{
				return !(this.GetClientContextSinkChain() is ClientContextTerminatorSink) || this.HasDynamicSinks || Context.HasGlobalDynamicSinks;
			}
		}

		// Token: 0x06004EF6 RID: 20214 RVA: 0x0011CDF8 File Offset: 0x0011AFF8
		public virtual IContextProperty GetProperty(string name)
		{
			if (this.context_properties == null)
			{
				return null;
			}
			foreach (IContextProperty contextProperty in this.context_properties)
			{
				if (contextProperty.Name == name)
				{
					return contextProperty;
				}
			}
			return null;
		}

		// Token: 0x06004EF7 RID: 20215 RVA: 0x0011CE64 File Offset: 0x0011B064
		public virtual void SetProperty(IContextProperty prop)
		{
			if (prop == null)
			{
				throw new ArgumentNullException("IContextProperty");
			}
			if (this == Context.DefaultContext)
			{
				throw new InvalidOperationException("Can not add properties to default context");
			}
			if (this.context_properties == null)
			{
				this.context_properties = new List<IContextProperty>();
			}
			this.context_properties.Add(prop);
		}

		// Token: 0x06004EF8 RID: 20216 RVA: 0x0011CEB4 File Offset: 0x0011B0B4
		public virtual void Freeze()
		{
			if (this.context_properties != null)
			{
				foreach (IContextProperty contextProperty in this.context_properties)
				{
					contextProperty.Freeze(this);
				}
			}
		}

		// Token: 0x06004EF9 RID: 20217 RVA: 0x0011CF10 File Offset: 0x0011B110
		public override string ToString()
		{
			return "ContextID: " + this.context_id;
		}

		// Token: 0x06004EFA RID: 20218 RVA: 0x0011CF28 File Offset: 0x0011B128
		internal IMessageSink GetServerContextSinkChain()
		{
			if (this.server_context_sink_chain == null)
			{
				if (Context.default_server_context_sink == null)
				{
					Context.default_server_context_sink = new ServerContextTerminatorSink();
				}
				this.server_context_sink_chain = Context.default_server_context_sink;
				if (this.context_properties != null)
				{
					for (int i = this.context_properties.Count - 1; i >= 0; i--)
					{
						IContributeServerContextSink contributeServerContextSink = this.context_properties[i] as IContributeServerContextSink;
						if (contributeServerContextSink != null)
						{
							this.server_context_sink_chain = contributeServerContextSink.GetServerContextSink(this.server_context_sink_chain);
						}
					}
				}
			}
			return this.server_context_sink_chain;
		}

		// Token: 0x06004EFB RID: 20219 RVA: 0x0011CFA8 File Offset: 0x0011B1A8
		internal IMessageSink GetClientContextSinkChain()
		{
			if (this.client_context_sink_chain == null)
			{
				this.client_context_sink_chain = new ClientContextTerminatorSink(this);
				if (this.context_properties != null)
				{
					foreach (IContextProperty contextProperty in this.context_properties)
					{
						IContributeClientContextSink contributeClientContextSink = contextProperty as IContributeClientContextSink;
						if (contributeClientContextSink != null)
						{
							this.client_context_sink_chain = contributeClientContextSink.GetClientContextSink(this.client_context_sink_chain);
						}
					}
				}
			}
			return this.client_context_sink_chain;
		}

		// Token: 0x06004EFC RID: 20220 RVA: 0x0011D030 File Offset: 0x0011B230
		internal IMessageSink CreateServerObjectSinkChain(MarshalByRefObject obj, bool forceInternalExecute)
		{
			IMessageSink messageSink = new StackBuilderSink(obj, forceInternalExecute);
			messageSink = new ServerObjectTerminatorSink(messageSink);
			messageSink = new LeaseSink(messageSink);
			if (this.context_properties != null)
			{
				for (int i = this.context_properties.Count - 1; i >= 0; i--)
				{
					IContributeObjectSink contributeObjectSink = this.context_properties[i] as IContributeObjectSink;
					if (contributeObjectSink != null)
					{
						messageSink = contributeObjectSink.GetObjectSink(obj, messageSink);
					}
				}
			}
			return messageSink;
		}

		// Token: 0x06004EFD RID: 20221 RVA: 0x0011D094 File Offset: 0x0011B294
		internal IMessageSink CreateEnvoySink(MarshalByRefObject serverObject)
		{
			IMessageSink messageSink = EnvoyTerminatorSink.Instance;
			if (this.context_properties != null)
			{
				foreach (IContextProperty contextProperty in this.context_properties)
				{
					IContributeEnvoySink contributeEnvoySink = contextProperty as IContributeEnvoySink;
					if (contributeEnvoySink != null)
					{
						messageSink = contributeEnvoySink.GetEnvoySink(serverObject, messageSink);
					}
				}
			}
			return messageSink;
		}

		// Token: 0x06004EFE RID: 20222 RVA: 0x0011D100 File Offset: 0x0011B300
		internal static Context SwitchToContext(Context newContext)
		{
			return AppDomain.InternalSetContext(newContext);
		}

		// Token: 0x06004EFF RID: 20223 RVA: 0x0011D108 File Offset: 0x0011B308
		internal static Context CreateNewContext(IConstructionCallMessage msg)
		{
			Context context = new Context();
			foreach (object obj in msg.ContextProperties)
			{
				IContextProperty contextProperty = (IContextProperty)obj;
				if (context.GetProperty(contextProperty.Name) == null)
				{
					context.SetProperty(contextProperty);
				}
			}
			context.Freeze();
			using (IEnumerator enumerator = msg.ContextProperties.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!((IContextProperty)enumerator.Current).IsNewContextOK(context))
					{
						throw new RemotingException("A context property did not approve the candidate context for activating the object");
					}
				}
			}
			return context;
		}

		// Token: 0x06004F00 RID: 20224 RVA: 0x0011D1D0 File Offset: 0x0011B3D0
		public void DoCallBack(CrossContextDelegate deleg)
		{
			lock (this)
			{
				if (this.callback_object == null)
				{
					Context context = Context.SwitchToContext(this);
					this.callback_object = new ContextCallbackObject();
					Context.SwitchToContext(context);
				}
			}
			this.callback_object.DoCallBack(deleg);
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06004F01 RID: 20225 RVA: 0x0011D230 File Offset: 0x0011B430
		private LocalDataStore MyLocalStore
		{
			get
			{
				if (this._localDataStore == null)
				{
					LocalDataStoreMgr localDataStoreMgr = Context._localDataStoreMgr;
					lock (localDataStoreMgr)
					{
						if (this._localDataStore == null)
						{
							this._localDataStore = Context._localDataStoreMgr.CreateLocalDataStore();
						}
					}
				}
				return this._localDataStore.Store;
			}
		}

		// Token: 0x06004F02 RID: 20226 RVA: 0x0011D29C File Offset: 0x0011B49C
		public static LocalDataStoreSlot AllocateDataSlot()
		{
			return Context._localDataStoreMgr.AllocateDataSlot();
		}

		// Token: 0x06004F03 RID: 20227 RVA: 0x0011D2A8 File Offset: 0x0011B4A8
		public static LocalDataStoreSlot AllocateNamedDataSlot(string name)
		{
			return Context._localDataStoreMgr.AllocateNamedDataSlot(name);
		}

		// Token: 0x06004F04 RID: 20228 RVA: 0x0011D2B5 File Offset: 0x0011B4B5
		public static void FreeNamedDataSlot(string name)
		{
			Context._localDataStoreMgr.FreeNamedDataSlot(name);
		}

		// Token: 0x06004F05 RID: 20229 RVA: 0x0011D2C2 File Offset: 0x0011B4C2
		public static LocalDataStoreSlot GetNamedDataSlot(string name)
		{
			return Context._localDataStoreMgr.GetNamedDataSlot(name);
		}

		// Token: 0x06004F06 RID: 20230 RVA: 0x0011D2CF File Offset: 0x0011B4CF
		public static object GetData(LocalDataStoreSlot slot)
		{
			return Thread.CurrentContext.MyLocalStore.GetData(slot);
		}

		// Token: 0x06004F07 RID: 20231 RVA: 0x0011D2E1 File Offset: 0x0011B4E1
		public static void SetData(LocalDataStoreSlot slot, object data)
		{
			Thread.CurrentContext.MyLocalStore.SetData(slot, data);
		}

		// Token: 0x04002A18 RID: 10776
		private int domain_id;

		// Token: 0x04002A19 RID: 10777
		private int context_id;

		// Token: 0x04002A1A RID: 10778
		private UIntPtr static_data;

		// Token: 0x04002A1B RID: 10779
		private UIntPtr data;

		// Token: 0x04002A1C RID: 10780
		[ContextStatic]
		private static object[] local_slots;

		// Token: 0x04002A1D RID: 10781
		private static IMessageSink default_server_context_sink;

		// Token: 0x04002A1E RID: 10782
		private IMessageSink server_context_sink_chain;

		// Token: 0x04002A1F RID: 10783
		private IMessageSink client_context_sink_chain;

		// Token: 0x04002A20 RID: 10784
		private List<IContextProperty> context_properties;

		// Token: 0x04002A21 RID: 10785
		private static int global_count;

		// Token: 0x04002A22 RID: 10786
		private volatile LocalDataStoreHolder _localDataStore;

		// Token: 0x04002A23 RID: 10787
		private static LocalDataStoreMgr _localDataStoreMgr = new LocalDataStoreMgr();

		// Token: 0x04002A24 RID: 10788
		private static DynamicPropertyCollection global_dynamic_properties;

		// Token: 0x04002A25 RID: 10789
		private DynamicPropertyCollection context_dynamic_properties;

		// Token: 0x04002A26 RID: 10790
		private ContextCallbackObject callback_object;
	}
}
