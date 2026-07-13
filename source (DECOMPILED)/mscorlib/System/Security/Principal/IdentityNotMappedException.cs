using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Security.Principal
{
	// Token: 0x02000622 RID: 1570
	[ComVisible(false)]
	[Serializable]
	public sealed class IdentityNotMappedException : SystemException
	{
		// Token: 0x06004442 RID: 17474 RVA: 0x000F0193 File Offset: 0x000EE393
		public IdentityNotMappedException()
			: base(Locale.GetText("Couldn't translate some identities."))
		{
		}

		// Token: 0x06004443 RID: 17475 RVA: 0x000C8163 File Offset: 0x000C6363
		public IdentityNotMappedException(string message)
			: base(message)
		{
		}

		// Token: 0x06004444 RID: 17476 RVA: 0x000C816C File Offset: 0x000C636C
		public IdentityNotMappedException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06004445 RID: 17477 RVA: 0x000F01A5 File Offset: 0x000EE3A5
		public IdentityReferenceCollection UnmappedIdentities
		{
			get
			{
				if (this._coll == null)
				{
					this._coll = new IdentityReferenceCollection();
				}
				return this._coll;
			}
		}

		// Token: 0x06004446 RID: 17478 RVA: 0x00002194 File Offset: 0x00000394
		[MonoTODO("not implemented")]
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x0400226C RID: 8812
		private IdentityReferenceCollection _coll;
	}
}
