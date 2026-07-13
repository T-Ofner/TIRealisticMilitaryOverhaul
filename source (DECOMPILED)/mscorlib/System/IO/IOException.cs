using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x020003A0 RID: 928
	[ComVisible(true)]
	[Serializable]
	public class IOException : SystemException
	{
		// Token: 0x06002B10 RID: 11024 RVA: 0x00099AE2 File Offset: 0x00097CE2
		public IOException()
			: base(Environment.GetResourceString("I/O error occurred."))
		{
			base.SetErrorCode(-2146232800);
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x00099AFF File Offset: 0x00097CFF
		public IOException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146232800);
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x00047AE8 File Offset: 0x00045CE8
		public IOException(string message, int hresult)
			: base(message)
		{
			base.SetErrorCode(hresult);
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x00099B13 File Offset: 0x00097D13
		internal IOException(string message, int hresult, string maybeFullPath)
			: base(message)
		{
			base.SetErrorCode(hresult);
			this._maybeFullPath = maybeFullPath;
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x00099B2A File Offset: 0x00097D2A
		public IOException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146232800);
		}

		// Token: 0x06002B15 RID: 11029 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected IOException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x040016A8 RID: 5800
		[NonSerialized]
		private string _maybeFullPath;
	}
}
