using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x02000218 RID: 536
	public sealed class ShaderVariantCollection : Object
	{
		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x060016BD RID: 5821
		public extern int shaderCount
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x060016BE RID: 5822
		public extern int variantCount
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x060016BF RID: 5823
		public extern bool isWarmedUp
		{
			[NativeName("IsWarmedUp")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x060016C0 RID: 5824
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern bool AddVariant(Shader shader, PassType passType, string[] keywords);

		// Token: 0x060016C1 RID: 5825
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern bool RemoveVariant(Shader shader, PassType passType, string[] keywords);

		// Token: 0x060016C2 RID: 5826
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern bool ContainsVariant(Shader shader, PassType passType, string[] keywords);

		// Token: 0x060016C3 RID: 5827
		[NativeName("ClearVariants")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void Clear();

		// Token: 0x060016C4 RID: 5828
		[NativeName("WarmupShaders")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void WarmUp();

		// Token: 0x060016C5 RID: 5829
		[NativeName("CreateFromScript")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Internal_Create([Writable] ShaderVariantCollection svc);

		// Token: 0x060016C6 RID: 5830 RVA: 0x00024D9F File Offset: 0x00022F9F
		public ShaderVariantCollection()
		{
			ShaderVariantCollection.Internal_Create(this);
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x00024DB0 File Offset: 0x00022FB0
		public bool Add(ShaderVariantCollection.ShaderVariant variant)
		{
			return this.AddVariant(variant.shader, variant.passType, variant.keywords);
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x00024DDC File Offset: 0x00022FDC
		public bool Remove(ShaderVariantCollection.ShaderVariant variant)
		{
			return this.RemoveVariant(variant.shader, variant.passType, variant.keywords);
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x00024E08 File Offset: 0x00023008
		public bool Contains(ShaderVariantCollection.ShaderVariant variant)
		{
			return this.ContainsVariant(variant.shader, variant.passType, variant.keywords);
		}

		// Token: 0x02000219 RID: 537
		public struct ShaderVariant
		{
			// Token: 0x060016CA RID: 5834
			[FreeFunction]
			[NativeConditional("UNITY_EDITOR")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			private static extern string CheckShaderVariant(Shader shader, PassType passType, string[] keywords);

			// Token: 0x060016CB RID: 5835 RVA: 0x00024E32 File Offset: 0x00023032
			public ShaderVariant(Shader shader, PassType passType, params string[] keywords)
			{
				this.shader = shader;
				this.passType = passType;
				this.keywords = keywords;
			}

			// Token: 0x0400079E RID: 1950
			public Shader shader;

			// Token: 0x0400079F RID: 1951
			public PassType passType;

			// Token: 0x040007A0 RID: 1952
			public string[] keywords;
		}
	}
}
