using System;
using System.Runtime.Serialization;
using System.Security;

namespace System.Text
{
	// Token: 0x0200028A RID: 650
	[Serializable]
	internal sealed class SurrogateEncoder : ISerializable, IObjectReference
	{
		// Token: 0x06001E17 RID: 7703 RVA: 0x0007173B File Offset: 0x0006F93B
		internal SurrogateEncoder(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.realEncoding = (Encoding)info.GetValue("m_encoding", typeof(Encoding));
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x00071771 File Offset: 0x0006F971
		[SecurityCritical]
		public object GetRealObject(StreamingContext context)
		{
			return this.realEncoding.GetEncoder();
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x0006AA94 File Offset: 0x00068C94
		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new ArgumentException(Environment.GetResourceString("Internal error in the runtime."));
		}

		// Token: 0x0400106E RID: 4206
		[NonSerialized]
		private Encoding realEncoding;
	}
}
