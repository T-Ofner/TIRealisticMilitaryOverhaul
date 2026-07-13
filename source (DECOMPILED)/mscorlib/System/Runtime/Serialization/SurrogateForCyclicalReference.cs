using System;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x020006CF RID: 1743
	internal sealed class SurrogateForCyclicalReference : ISerializationSurrogate
	{
		// Token: 0x060049EB RID: 18923 RVA: 0x00109149 File Offset: 0x00107349
		internal SurrogateForCyclicalReference(ISerializationSurrogate innerSurrogate)
		{
			if (innerSurrogate == null)
			{
				throw new ArgumentNullException("innerSurrogate");
			}
			this.innerSurrogate = innerSurrogate;
		}

		// Token: 0x060049EC RID: 18924 RVA: 0x00109166 File Offset: 0x00107366
		[SecurityCritical]
		public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			this.innerSurrogate.GetObjectData(obj, info, context);
		}

		// Token: 0x060049ED RID: 18925 RVA: 0x00109176 File Offset: 0x00107376
		[SecurityCritical]
		public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			return this.innerSurrogate.SetObjectData(obj, info, context, selector);
		}

		// Token: 0x040026B3 RID: 9907
		private ISerializationSurrogate innerSurrogate;
	}
}
