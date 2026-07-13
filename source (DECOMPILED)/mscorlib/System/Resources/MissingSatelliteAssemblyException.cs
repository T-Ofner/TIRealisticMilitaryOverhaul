using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Resources
{
	// Token: 0x020002A2 RID: 674
	[ComVisible(true)]
	[Serializable]
	public class MissingSatelliteAssemblyException : SystemException
	{
		// Token: 0x06001F04 RID: 7940 RVA: 0x00078BCD File Offset: 0x00076DCD
		public MissingSatelliteAssemblyException()
			: base(Environment.GetResourceString("Resource lookup fell back to the ultimate fallback resources in a satellite assembly, but that satellite either was not found or could not be loaded. Please consider reinstalling or repairing the application."))
		{
			base.SetErrorCode(-2146233034);
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x00078BEA File Offset: 0x00076DEA
		public MissingSatelliteAssemblyException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233034);
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x00078BFE File Offset: 0x00076DFE
		public MissingSatelliteAssemblyException(string message, string cultureName)
			: base(message)
		{
			base.SetErrorCode(-2146233034);
			this._cultureName = cultureName;
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x00078C19 File Offset: 0x00076E19
		public MissingSatelliteAssemblyException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233034);
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected MissingSatelliteAssemblyException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06001F09 RID: 7945 RVA: 0x00078C2E File Offset: 0x00076E2E
		public string CultureName
		{
			get
			{
				return this._cultureName;
			}
		}

		// Token: 0x040010BE RID: 4286
		private string _cultureName;
	}
}
