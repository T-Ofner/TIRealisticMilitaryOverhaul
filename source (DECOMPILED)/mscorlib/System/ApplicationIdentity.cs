using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000204 RID: 516
	[ComVisible(false)]
	[Serializable]
	public sealed class ApplicationIdentity : ISerializable
	{
		// Token: 0x0600181E RID: 6174 RVA: 0x0005D777 File Offset: 0x0005B977
		public ApplicationIdentity(string applicationIdentityFullName)
		{
			if (applicationIdentityFullName == null)
			{
				throw new ArgumentNullException("applicationIdentityFullName");
			}
			if (applicationIdentityFullName.IndexOf(", Culture=") == -1)
			{
				this._fullName = applicationIdentityFullName + ", Culture=neutral";
				return;
			}
			this._fullName = applicationIdentityFullName;
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x0600181F RID: 6175 RVA: 0x0005D7B4 File Offset: 0x0005B9B4
		public string CodeBase
		{
			get
			{
				return this._codeBase;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06001820 RID: 6176 RVA: 0x0005D7BC File Offset: 0x0005B9BC
		public string FullName
		{
			get
			{
				return this._fullName;
			}
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x0005D7BC File Offset: 0x0005B9BC
		public override string ToString()
		{
			return this._fullName;
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x0005D108 File Offset: 0x0005B308
		[MonoTODO("Missing serialization")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
		}

		// Token: 0x04000C7A RID: 3194
		private string _fullName;

		// Token: 0x04000C7B RID: 3195
		private string _codeBase;
	}
}
