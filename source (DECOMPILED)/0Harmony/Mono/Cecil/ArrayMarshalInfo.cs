using System;

namespace Mono.Cecil
{
	// Token: 0x0200023F RID: 575
	internal sealed class ArrayMarshalInfo : MarshalInfo
	{
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0002A593 File Offset: 0x00028793
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x0002A59B File Offset: 0x0002879B
		public NativeType ElementType
		{
			get
			{
				return this.element_type;
			}
			set
			{
				this.element_type = value;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x0002A5A4 File Offset: 0x000287A4
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x0002A5AC File Offset: 0x000287AC
		public int SizeParameterIndex
		{
			get
			{
				return this.size_parameter_index;
			}
			set
			{
				this.size_parameter_index = value;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x0002A5B5 File Offset: 0x000287B5
		// (set) Token: 0x06000C9B RID: 3227 RVA: 0x0002A5BD File Offset: 0x000287BD
		public int Size
		{
			get
			{
				return this.size;
			}
			set
			{
				this.size = value;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000C9C RID: 3228 RVA: 0x0002A5C6 File Offset: 0x000287C6
		// (set) Token: 0x06000C9D RID: 3229 RVA: 0x0002A5CE File Offset: 0x000287CE
		public int SizeParameterMultiplier
		{
			get
			{
				return this.size_parameter_multiplier;
			}
			set
			{
				this.size_parameter_multiplier = value;
			}
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0002A5D7 File Offset: 0x000287D7
		public ArrayMarshalInfo()
			: base(NativeType.Array)
		{
			this.element_type = NativeType.None;
			this.size_parameter_index = -1;
			this.size = -1;
			this.size_parameter_multiplier = -1;
		}

		// Token: 0x04000376 RID: 886
		internal NativeType element_type;

		// Token: 0x04000377 RID: 887
		internal int size_parameter_index;

		// Token: 0x04000378 RID: 888
		internal int size;

		// Token: 0x04000379 RID: 889
		internal int size_parameter_multiplier;
	}
}
