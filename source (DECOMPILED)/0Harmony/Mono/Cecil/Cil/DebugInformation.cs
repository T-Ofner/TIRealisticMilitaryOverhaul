using System;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002F0 RID: 752
	internal abstract class DebugInformation : ICustomDebugInformationProvider, IMetadataTokenProvider
	{
		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600133A RID: 4922 RVA: 0x0003DC63 File Offset: 0x0003BE63
		// (set) Token: 0x0600133B RID: 4923 RVA: 0x0003DC6B File Offset: 0x0003BE6B
		public MetadataToken MetadataToken
		{
			get
			{
				return this.token;
			}
			set
			{
				this.token = value;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x0003DC74 File Offset: 0x0003BE74
		public bool HasCustomDebugInformations
		{
			get
			{
				return !this.custom_infos.IsNullOrEmpty<CustomDebugInformation>();
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x0003DC84 File Offset: 0x0003BE84
		public Collection<CustomDebugInformation> CustomDebugInformations
		{
			get
			{
				if (this.custom_infos == null)
				{
					Interlocked.CompareExchange<Collection<CustomDebugInformation>>(ref this.custom_infos, new Collection<CustomDebugInformation>(), null);
				}
				return this.custom_infos;
			}
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x00002B15 File Offset: 0x00000D15
		internal DebugInformation()
		{
		}

		// Token: 0x04000990 RID: 2448
		internal MetadataToken token;

		// Token: 0x04000991 RID: 2449
		internal Collection<CustomDebugInformation> custom_infos;
	}
}
