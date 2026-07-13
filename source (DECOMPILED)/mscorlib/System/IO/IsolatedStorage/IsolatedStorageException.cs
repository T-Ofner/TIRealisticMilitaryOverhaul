using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.IO.IsolatedStorage
{
	// Token: 0x020003EA RID: 1002
	[ComVisible(true)]
	[Serializable]
	public class IsolatedStorageException : Exception
	{
		// Token: 0x06002F17 RID: 12055 RVA: 0x000A87C4 File Offset: 0x000A69C4
		public IsolatedStorageException()
			: base(Locale.GetText("An Isolated storage operation failed."))
		{
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x00047B84 File Offset: 0x00045D84
		public IsolatedStorageException(string message)
			: base(message)
		{
		}

		// Token: 0x06002F19 RID: 12057 RVA: 0x00047B8D File Offset: 0x00045D8D
		public IsolatedStorageException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x06002F1A RID: 12058 RVA: 0x000325DC File Offset: 0x000307DC
		protected IsolatedStorageException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
