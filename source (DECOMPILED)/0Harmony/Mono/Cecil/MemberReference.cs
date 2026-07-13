using System;

namespace Mono.Cecil
{
	// Token: 0x02000245 RID: 581
	internal abstract class MemberReference : IMetadataTokenProvider
	{
		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x0002A7A0 File Offset: 0x000289A0
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x0002A7A8 File Offset: 0x000289A8
		public virtual string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				if (this.IsWindowsRuntimeProjection && value != this.name)
				{
					throw new InvalidOperationException();
				}
				this.name = value;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000CBE RID: 3262
		public abstract string FullName { get; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x0002A7CD File Offset: 0x000289CD
		// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x0002A7D5 File Offset: 0x000289D5
		public virtual TypeReference DeclaringType
		{
			get
			{
				return this.declaring_type;
			}
			set
			{
				this.declaring_type = value;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x0002A7DE File Offset: 0x000289DE
		// (set) Token: 0x06000CC2 RID: 3266 RVA: 0x0002A7E6 File Offset: 0x000289E6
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

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x0002A7EF File Offset: 0x000289EF
		public bool IsWindowsRuntimeProjection
		{
			get
			{
				return this.projection != null;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x0002A7FC File Offset: 0x000289FC
		internal bool HasImage
		{
			get
			{
				ModuleDefinition module = this.Module;
				return module != null && module.HasImage;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x0002A81B File Offset: 0x00028A1B
		public virtual ModuleDefinition Module
		{
			get
			{
				if (this.declaring_type == null)
				{
					return null;
				}
				return this.declaring_type.Module;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x0001908C File Offset: 0x0001728C
		public virtual bool IsDefinition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x0002A832 File Offset: 0x00028A32
		public virtual bool ContainsGenericParameter
		{
			get
			{
				return this.declaring_type != null && this.declaring_type.ContainsGenericParameter;
			}
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00002B15 File Offset: 0x00000D15
		internal MemberReference()
		{
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0002A849 File Offset: 0x00028A49
		internal MemberReference(string name)
		{
			this.name = name ?? string.Empty;
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x0002A861 File Offset: 0x00028A61
		internal string MemberFullName()
		{
			if (this.declaring_type == null)
			{
				return this.name;
			}
			return this.declaring_type.FullName + "::" + this.name;
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x0002A88D File Offset: 0x00028A8D
		public IMemberDefinition Resolve()
		{
			return this.ResolveDefinition();
		}

		// Token: 0x06000CCC RID: 3276
		protected abstract IMemberDefinition ResolveDefinition();

		// Token: 0x06000CCD RID: 3277 RVA: 0x0002A895 File Offset: 0x00028A95
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000383 RID: 899
		private string name;

		// Token: 0x04000384 RID: 900
		private TypeReference declaring_type;

		// Token: 0x04000385 RID: 901
		internal MetadataToken token;

		// Token: 0x04000386 RID: 902
		internal object projection;
	}
}
