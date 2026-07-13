using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x02000312 RID: 786
	[ComVisible(true)]
	[Serializable]
	public class CustomAttributeFormatException : FormatException
	{
		// Token: 0x06002267 RID: 8807 RVA: 0x0008176F File Offset: 0x0007F96F
		public CustomAttributeFormatException()
			: base(Locale.GetText("The Binary format of the custom attribute is invalid."))
		{
		}

		// Token: 0x06002268 RID: 8808 RVA: 0x00081781 File Offset: 0x0007F981
		public CustomAttributeFormatException(string message)
			: base(message)
		{
		}

		// Token: 0x06002269 RID: 8809 RVA: 0x0008178A File Offset: 0x0007F98A
		public CustomAttributeFormatException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x0600226A RID: 8810 RVA: 0x00081794 File Offset: 0x0007F994
		protected CustomAttributeFormatException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
