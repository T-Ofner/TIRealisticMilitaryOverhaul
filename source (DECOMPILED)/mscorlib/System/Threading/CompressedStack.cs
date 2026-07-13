using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using Unity;

namespace System.Threading
{
	// Token: 0x020004A1 RID: 1185
	[Serializable]
	public sealed class CompressedStack : ISerializable
	{
		// Token: 0x060037A6 RID: 14246 RVA: 0x000CAF54 File Offset: 0x000C9154
		internal CompressedStack(int length)
		{
			if (length > 0)
			{
				this._list = new ArrayList(length);
			}
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x000CAF6C File Offset: 0x000C916C
		internal CompressedStack(CompressedStack cs)
		{
			if (cs != null && cs._list != null)
			{
				this._list = (ArrayList)cs._list.Clone();
			}
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x000CAF95 File Offset: 0x000C9195
		[ComVisible(false)]
		public CompressedStack CreateCopy()
		{
			return new CompressedStack(this);
		}

		// Token: 0x060037A9 RID: 14249 RVA: 0x00014B5A File Offset: 0x00012D5A
		public static CompressedStack Capture()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060037AA RID: 14250 RVA: 0x00014B5A File Offset: 0x00012D5A
		[SecurityCritical]
		public static CompressedStack GetCompressedStack()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060037AB RID: 14251 RVA: 0x0005D108 File Offset: 0x0005B308
		[MonoTODO("incomplete")]
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
		}

		// Token: 0x060037AC RID: 14252 RVA: 0x00014B5A File Offset: 0x00012D5A
		[SecurityCritical]
		public static void Run(CompressedStack compressedStack, ContextCallback callback, object state)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x000CAF9D File Offset: 0x000C919D
		internal bool Equals(CompressedStack cs)
		{
			if (this.IsEmpty())
			{
				return cs.IsEmpty();
			}
			return !cs.IsEmpty() && this._list.Count == cs._list.Count;
		}

		// Token: 0x060037AE RID: 14254 RVA: 0x000CAFD3 File Offset: 0x000C91D3
		internal bool IsEmpty()
		{
			return this._list == null || this._list.Count == 0;
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x060037AF RID: 14255 RVA: 0x000CAFED File Offset: 0x000C91ED
		internal IList List
		{
			get
			{
				return this._list;
			}
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal CompressedStack()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001D3F RID: 7487
		private ArrayList _list;
	}
}
