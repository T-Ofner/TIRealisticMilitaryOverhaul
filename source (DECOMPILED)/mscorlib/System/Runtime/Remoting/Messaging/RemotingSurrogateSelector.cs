using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000823 RID: 2083
	[ComVisible(true)]
	public class RemotingSurrogateSelector : ISurrogateSelector
	{
		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x0600534A RID: 21322 RVA: 0x00125503 File Offset: 0x00123703
		// (set) Token: 0x0600534B RID: 21323 RVA: 0x0012550B File Offset: 0x0012370B
		public MessageSurrogateFilter Filter
		{
			get
			{
				return this._filter;
			}
			set
			{
				this._filter = value;
			}
		}

		// Token: 0x0600534C RID: 21324 RVA: 0x00125514 File Offset: 0x00123714
		[SecurityCritical]
		public virtual void ChainSelector(ISurrogateSelector selector)
		{
			if (this._next != null)
			{
				selector.ChainSelector(this._next);
			}
			this._next = selector;
		}

		// Token: 0x0600534D RID: 21325 RVA: 0x00125531 File Offset: 0x00123731
		[SecurityCritical]
		public virtual ISurrogateSelector GetNextSelector()
		{
			return this._next;
		}

		// Token: 0x0600534E RID: 21326 RVA: 0x00125539 File Offset: 0x00123739
		public object GetRootObject()
		{
			return this._rootObj;
		}

		// Token: 0x0600534F RID: 21327 RVA: 0x00125544 File Offset: 0x00123744
		[SecurityCritical]
		public virtual ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector ssout)
		{
			if (type.IsMarshalByRef)
			{
				ssout = this;
				return RemotingSurrogateSelector._objRemotingSurrogate;
			}
			if (RemotingSurrogateSelector.s_cachedTypeObjRef.IsAssignableFrom(type))
			{
				ssout = this;
				return RemotingSurrogateSelector._objRefSurrogate;
			}
			if (this._next != null)
			{
				return this._next.GetSurrogate(type, context, out ssout);
			}
			ssout = null;
			return null;
		}

		// Token: 0x06005350 RID: 21328 RVA: 0x00125593 File Offset: 0x00123793
		public void SetRootObject(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException();
			}
			this._rootObj = obj;
		}

		// Token: 0x06005351 RID: 21329 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public virtual void UseSoapFormat()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002B52 RID: 11090
		private static Type s_cachedTypeObjRef = typeof(ObjRef);

		// Token: 0x04002B53 RID: 11091
		private static ObjRefSurrogate _objRefSurrogate = new ObjRefSurrogate();

		// Token: 0x04002B54 RID: 11092
		private static RemotingSurrogate _objRemotingSurrogate = new RemotingSurrogate();

		// Token: 0x04002B55 RID: 11093
		private object _rootObj;

		// Token: 0x04002B56 RID: 11094
		private MessageSurrogateFilter _filter;

		// Token: 0x04002B57 RID: 11095
		private ISurrogateSelector _next;
	}
}
