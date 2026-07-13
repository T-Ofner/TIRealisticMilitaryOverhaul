using System;

namespace Mono.Cecil
{
	// Token: 0x02000240 RID: 576
	internal sealed class CustomMarshalInfo : MarshalInfo
	{
		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x0002A5FE File Offset: 0x000287FE
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x0002A606 File Offset: 0x00028806
		public Guid Guid
		{
			get
			{
				return this.guid;
			}
			set
			{
				this.guid = value;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x0002A60F File Offset: 0x0002880F
		// (set) Token: 0x06000CA2 RID: 3234 RVA: 0x0002A617 File Offset: 0x00028817
		public string UnmanagedType
		{
			get
			{
				return this.unmanaged_type;
			}
			set
			{
				this.unmanaged_type = value;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x0002A620 File Offset: 0x00028820
		// (set) Token: 0x06000CA4 RID: 3236 RVA: 0x0002A628 File Offset: 0x00028828
		public TypeReference ManagedType
		{
			get
			{
				return this.managed_type;
			}
			set
			{
				this.managed_type = value;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x0002A631 File Offset: 0x00028831
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x0002A639 File Offset: 0x00028839
		public string Cookie
		{
			get
			{
				return this.cookie;
			}
			set
			{
				this.cookie = value;
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0002A642 File Offset: 0x00028842
		public CustomMarshalInfo()
			: base(NativeType.CustomMarshaler)
		{
		}

		// Token: 0x0400037A RID: 890
		internal Guid guid;

		// Token: 0x0400037B RID: 891
		internal string unmanaged_type;

		// Token: 0x0400037C RID: 892
		internal TypeReference managed_type;

		// Token: 0x0400037D RID: 893
		internal string cookie;
	}
}
