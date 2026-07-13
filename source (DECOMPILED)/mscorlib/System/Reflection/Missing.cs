using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Reflection
{
	// Token: 0x020002F6 RID: 758
	[ComVisible(true)]
	[Serializable]
	public sealed class Missing : ISerializable
	{
		// Token: 0x060020EF RID: 8431 RVA: 0x00002111 File Offset: 0x00000311
		private Missing()
		{
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x0007EFCB File Offset: 0x0007D1CB
		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			UnitySerializationHolder.GetUnitySerializationInfo(info, this);
		}

		// Token: 0x0400128D RID: 4749
		public static readonly Missing Value = new Missing();
	}
}
