using System;

namespace Mono.Cecil
{
	// Token: 0x02000275 RID: 629
	internal abstract class Resource
	{
		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000F52 RID: 3922 RVA: 0x0002EE6D File Offset: 0x0002D06D
		// (set) Token: 0x06000F53 RID: 3923 RVA: 0x0002EE75 File Offset: 0x0002D075
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x0002EE7E File Offset: 0x0002D07E
		// (set) Token: 0x06000F55 RID: 3925 RVA: 0x0002EE86 File Offset: 0x0002D086
		public ManifestResourceAttributes Attributes
		{
			get
			{
				return (ManifestResourceAttributes)this.attributes;
			}
			set
			{
				this.attributes = (uint)value;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000F56 RID: 3926
		public abstract ResourceType ResourceType { get; }

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x0002EE8F File Offset: 0x0002D08F
		// (set) Token: 0x06000F58 RID: 3928 RVA: 0x0002EE9E File Offset: 0x0002D09E
		public bool IsPublic
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 1U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 1U, value);
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x0002EEB4 File Offset: 0x0002D0B4
		// (set) Token: 0x06000F5A RID: 3930 RVA: 0x0002EEC3 File Offset: 0x0002D0C3
		public bool IsPrivate
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7U, 2U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7U, 2U, value);
			}
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x0002EED9 File Offset: 0x0002D0D9
		internal Resource(string name, ManifestResourceAttributes attributes)
		{
			this.name = name;
			this.attributes = (uint)attributes;
		}

		// Token: 0x040004E0 RID: 1248
		private string name;

		// Token: 0x040004E1 RID: 1249
		private uint attributes;
	}
}
