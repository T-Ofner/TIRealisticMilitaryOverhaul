using System;
using System.Runtime.Serialization;
using System.Security;
using Unity;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000851 RID: 2129
	[Serializable]
	public sealed class RuntimeWrappedException : Exception
	{
		// Token: 0x06005406 RID: 21510 RVA: 0x00127154 File Offset: 0x00125354
		private RuntimeWrappedException(object thrownObject)
			: base(Environment.GetResourceString("An object that does not derive from System.Exception has been wrapped in a RuntimeWrappedException."))
		{
			base.SetErrorCode(-2146233026);
			this.m_wrappedException = thrownObject;
		}

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06005407 RID: 21511 RVA: 0x00127178 File Offset: 0x00125378
		public object WrappedException
		{
			get
			{
				return this.m_wrappedException;
			}
		}

		// Token: 0x06005408 RID: 21512 RVA: 0x00127180 File Offset: 0x00125380
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("WrappedException", this.m_wrappedException, typeof(object));
		}

		// Token: 0x06005409 RID: 21513 RVA: 0x001271B3 File Offset: 0x001253B3
		internal RuntimeWrappedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.m_wrappedException = info.GetValue("WrappedException", typeof(object));
		}

		// Token: 0x0600540A RID: 21514 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal RuntimeWrappedException()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04002BA5 RID: 11173
		private object m_wrappedException;
	}
}
