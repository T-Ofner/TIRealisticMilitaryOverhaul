using System;
using System.Threading;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x0200024E RID: 590
	internal sealed class MethodDefinition : MethodReference, IMemberDefinition, ICustomAttributeProvider, IMetadataTokenProvider, ISecurityDeclarationProvider, ICustomDebugInformationProvider
	{
		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x0002B7D5 File Offset: 0x000299D5
		// (set) Token: 0x06000D18 RID: 3352 RVA: 0x0002B7DD File Offset: 0x000299DD
		public override string Name
		{
			get
			{
				return base.Name;
			}
			set
			{
				if (base.IsWindowsRuntimeProjection && value != base.Name)
				{
					throw new InvalidOperationException();
				}
				base.Name = value;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x0002B802 File Offset: 0x00029A02
		// (set) Token: 0x06000D1A RID: 3354 RVA: 0x0002B80A File Offset: 0x00029A0A
		public MethodAttributes Attributes
		{
			get
			{
				return (MethodAttributes)this.attributes;
			}
			set
			{
				if (base.IsWindowsRuntimeProjection && value != (MethodAttributes)this.attributes)
				{
					throw new InvalidOperationException();
				}
				this.attributes = (ushort)value;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x0002B82A File Offset: 0x00029A2A
		// (set) Token: 0x06000D1C RID: 3356 RVA: 0x0002B832 File Offset: 0x00029A32
		public MethodImplAttributes ImplAttributes
		{
			get
			{
				return (MethodImplAttributes)this.impl_attributes;
			}
			set
			{
				if (base.IsWindowsRuntimeProjection && value != (MethodImplAttributes)this.impl_attributes)
				{
					throw new InvalidOperationException();
				}
				this.impl_attributes = (ushort)value;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x0002B852 File Offset: 0x00029A52
		// (set) Token: 0x06000D1E RID: 3358 RVA: 0x0002B890 File Offset: 0x00029A90
		public MethodSemanticsAttributes SemanticsAttributes
		{
			get
			{
				if (this.sem_attrs_ready)
				{
					return this.sem_attrs;
				}
				if (base.HasImage)
				{
					this.ReadSemantics();
					return this.sem_attrs;
				}
				this.sem_attrs = MethodSemanticsAttributes.None;
				this.sem_attrs_ready = true;
				return this.sem_attrs;
			}
			set
			{
				this.sem_attrs = value;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x0002B899 File Offset: 0x00029A99
		// (set) Token: 0x06000D20 RID: 3360 RVA: 0x00028152 File Offset: 0x00026352
		internal MethodDefinitionProjection WindowsRuntimeProjection
		{
			get
			{
				return (MethodDefinitionProjection)this.projection;
			}
			set
			{
				this.projection = value;
			}
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0002B8A8 File Offset: 0x00029AA8
		internal void ReadSemantics()
		{
			if (this.sem_attrs_ready)
			{
				return;
			}
			ModuleDefinition module = this.Module;
			if (module == null)
			{
				return;
			}
			if (!module.HasImage)
			{
				return;
			}
			object syncRoot = module.SyncRoot;
			lock (syncRoot)
			{
				if (!this.sem_attrs_ready)
				{
					module.Read<MethodDefinition>(this, delegate(MethodDefinition method, MetadataReader reader)
					{
						reader.ReadAllSemantics(method);
					});
				}
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x0002B934 File Offset: 0x00029B34
		public bool HasSecurityDeclarations
		{
			get
			{
				if (this.security_declarations != null)
				{
					return this.security_declarations.Count > 0;
				}
				return this.GetHasSecurityDeclarations(this.Module);
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000D23 RID: 3363 RVA: 0x0002B959 File Offset: 0x00029B59
		public Collection<SecurityDeclaration> SecurityDeclarations
		{
			get
			{
				return this.security_declarations ?? this.GetSecurityDeclarations(ref this.security_declarations, this.Module);
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x0002B977 File Offset: 0x00029B77
		public bool HasCustomAttributes
		{
			get
			{
				if (this.custom_attributes != null)
				{
					return this.custom_attributes.Count > 0;
				}
				return this.GetHasCustomAttributes(this.Module);
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x0002B99C File Offset: 0x00029B9C
		public Collection<CustomAttribute> CustomAttributes
		{
			get
			{
				return this.custom_attributes ?? this.GetCustomAttributes(ref this.custom_attributes, this.Module);
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x0002B9BA File Offset: 0x00029BBA
		public int RVA
		{
			get
			{
				return (int)this.rva;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x0002B9C4 File Offset: 0x00029BC4
		public bool HasBody
		{
			get
			{
				return (this.attributes & 1024) == 0 && (this.attributes & 8192) == 0 && (this.impl_attributes & 4096) == 0 && (this.impl_attributes & 1) == 0 && (this.impl_attributes & 4) == 0 && (this.impl_attributes & 3) == 0;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x0002BA1C File Offset: 0x00029C1C
		// (set) Token: 0x06000D29 RID: 3369 RVA: 0x0002BA9C File Offset: 0x00029C9C
		public MethodBody Body
		{
			get
			{
				MethodBody methodBody = this.body;
				if (methodBody != null)
				{
					return methodBody;
				}
				if (!this.HasBody)
				{
					return null;
				}
				if (base.HasImage && this.rva != 0U)
				{
					return this.Module.Read<MethodDefinition, MethodBody>(ref this.body, this, (MethodDefinition method, MetadataReader reader) => reader.ReadMethodBody(method));
				}
				Interlocked.CompareExchange<MethodBody>(ref this.body, new MethodBody(this), null);
				return this.body;
			}
			set
			{
				ModuleDefinition module = this.Module;
				if (module == null)
				{
					this.body = value;
					return;
				}
				object syncRoot = module.SyncRoot;
				lock (syncRoot)
				{
					this.body = value;
					if (value == null)
					{
						this.debug_info = null;
					}
				}
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x0002BAFC File Offset: 0x00029CFC
		// (set) Token: 0x06000D2B RID: 3371 RVA: 0x0002BB2A File Offset: 0x00029D2A
		public MethodDebugInformation DebugInformation
		{
			get
			{
				Mixin.Read(this.Body);
				if (this.debug_info == null)
				{
					Interlocked.CompareExchange<MethodDebugInformation>(ref this.debug_info, new MethodDebugInformation(this), null);
				}
				return this.debug_info;
			}
			set
			{
				this.debug_info = value;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x0002BB33 File Offset: 0x00029D33
		public bool HasPInvokeInfo
		{
			get
			{
				return this.pinvoke != null || this.IsPInvokeImpl;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x0002BB48 File Offset: 0x00029D48
		// (set) Token: 0x06000D2E RID: 3374 RVA: 0x0002BBA7 File Offset: 0x00029DA7
		public PInvokeInfo PInvokeInfo
		{
			get
			{
				if (this.pinvoke != null)
				{
					return this.pinvoke;
				}
				if (base.HasImage && this.IsPInvokeImpl)
				{
					return this.Module.Read<MethodDefinition, PInvokeInfo>(ref this.pinvoke, this, (MethodDefinition method, MetadataReader reader) => reader.ReadPInvokeInfo(method));
				}
				return null;
			}
			set
			{
				this.IsPInvokeImpl = true;
				this.pinvoke = value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x0002BBB8 File Offset: 0x00029DB8
		public bool HasOverrides
		{
			get
			{
				if (this.overrides != null)
				{
					return this.overrides.Count > 0;
				}
				if (base.HasImage)
				{
					return this.Module.Read<MethodDefinition, bool>(this, (MethodDefinition method, MetadataReader reader) => reader.HasOverrides(method));
				}
				return false;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x0002BC14 File Offset: 0x00029E14
		public Collection<MethodReference> Overrides
		{
			get
			{
				if (this.overrides != null)
				{
					return this.overrides;
				}
				if (base.HasImage)
				{
					return this.Module.Read<MethodDefinition, Collection<MethodReference>>(ref this.overrides, this, (MethodDefinition method, MetadataReader reader) => reader.ReadOverrides(method));
				}
				Interlocked.CompareExchange<Collection<MethodReference>>(ref this.overrides, new Collection<MethodReference>(), null);
				return this.overrides;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x0002BC82 File Offset: 0x00029E82
		public override bool HasGenericParameters
		{
			get
			{
				if (this.generic_parameters != null)
				{
					return this.generic_parameters.Count > 0;
				}
				return this.GetHasGenericParameters(this.Module);
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x0002BCA7 File Offset: 0x00029EA7
		public override Collection<GenericParameter> GenericParameters
		{
			get
			{
				return this.generic_parameters ?? this.GetGenericParameters(ref this.generic_parameters, this.Module);
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x0002BCC5 File Offset: 0x00029EC5
		public bool HasCustomDebugInformations
		{
			get
			{
				Mixin.Read(this.Body);
				return !this.custom_infos.IsNullOrEmpty<CustomDebugInformation>();
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x0002BCE0 File Offset: 0x00029EE0
		public Collection<CustomDebugInformation> CustomDebugInformations
		{
			get
			{
				Mixin.Read(this.Body);
				if (this.custom_infos == null)
				{
					Interlocked.CompareExchange<Collection<CustomDebugInformation>>(ref this.custom_infos, new Collection<CustomDebugInformation>(), null);
				}
				return this.custom_infos;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x0002BD0D File Offset: 0x00029F0D
		// (set) Token: 0x06000D36 RID: 3382 RVA: 0x0002BD1C File Offset: 0x00029F1C
		public bool IsCompilerControlled
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 0U, value);
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x0002BD32 File Offset: 0x00029F32
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x0002BD41 File Offset: 0x00029F41
		public bool IsPrivate
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 1U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 1U, value);
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x0002BD57 File Offset: 0x00029F57
		// (set) Token: 0x06000D3A RID: 3386 RVA: 0x0002BD66 File Offset: 0x00029F66
		public bool IsFamilyAndAssembly
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 2U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 2U, value);
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x0002BD7C File Offset: 0x00029F7C
		// (set) Token: 0x06000D3C RID: 3388 RVA: 0x0002BD8B File Offset: 0x00029F8B
		public bool IsAssembly
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 3U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 3U, value);
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x0002BDA1 File Offset: 0x00029FA1
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x0002BDB0 File Offset: 0x00029FB0
		public bool IsFamily
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 4U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 4U, value);
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x0002BDC6 File Offset: 0x00029FC6
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x0002BDD5 File Offset: 0x00029FD5
		public bool IsFamilyOrAssembly
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 5U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 5U, value);
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x0002BDEB File Offset: 0x00029FEB
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x0002BDFA File Offset: 0x00029FFA
		public bool IsPublic
		{
			get
			{
				return this.attributes.GetMaskedAttributes(7, 6U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(7, 6U, value);
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x0002BE10 File Offset: 0x0002A010
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x0002BE1F File Offset: 0x0002A01F
		public bool IsStatic
		{
			get
			{
				return this.attributes.GetAttributes(16);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(16, value);
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x0002BE35 File Offset: 0x0002A035
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x0002BE44 File Offset: 0x0002A044
		public bool IsFinal
		{
			get
			{
				return this.attributes.GetAttributes(32);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(32, value);
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x0002BE5A File Offset: 0x0002A05A
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x0002BE69 File Offset: 0x0002A069
		public bool IsVirtual
		{
			get
			{
				return this.attributes.GetAttributes(64);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(64, value);
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x0002BE7F File Offset: 0x0002A07F
		// (set) Token: 0x06000D4A RID: 3402 RVA: 0x0002BE91 File Offset: 0x0002A091
		public bool IsHideBySig
		{
			get
			{
				return this.attributes.GetAttributes(128);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(128, value);
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x0002BEAA File Offset: 0x0002A0AA
		// (set) Token: 0x06000D4C RID: 3404 RVA: 0x0002BEBD File Offset: 0x0002A0BD
		public bool IsReuseSlot
		{
			get
			{
				return this.attributes.GetMaskedAttributes(256, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(256, 0U, value);
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x0002BED7 File Offset: 0x0002A0D7
		// (set) Token: 0x06000D4E RID: 3406 RVA: 0x0002BEEE File Offset: 0x0002A0EE
		public bool IsNewSlot
		{
			get
			{
				return this.attributes.GetMaskedAttributes(256, 256U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(256, 256U, value);
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x0002BF0C File Offset: 0x0002A10C
		// (set) Token: 0x06000D50 RID: 3408 RVA: 0x0002BF1E File Offset: 0x0002A11E
		public bool IsCheckAccessOnOverride
		{
			get
			{
				return this.attributes.GetAttributes(512);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(512, value);
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x0002BF37 File Offset: 0x0002A137
		// (set) Token: 0x06000D52 RID: 3410 RVA: 0x0002BF49 File Offset: 0x0002A149
		public bool IsAbstract
		{
			get
			{
				return this.attributes.GetAttributes(1024);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(1024, value);
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x0002BF62 File Offset: 0x0002A162
		// (set) Token: 0x06000D54 RID: 3412 RVA: 0x0002BF74 File Offset: 0x0002A174
		public bool IsSpecialName
		{
			get
			{
				return this.attributes.GetAttributes(2048);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(2048, value);
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0002BF8D File Offset: 0x0002A18D
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x0002BF9F File Offset: 0x0002A19F
		public bool IsPInvokeImpl
		{
			get
			{
				return this.attributes.GetAttributes(8192);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(8192, value);
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x0002BFB8 File Offset: 0x0002A1B8
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x0002BFC6 File Offset: 0x0002A1C6
		public bool IsUnmanagedExport
		{
			get
			{
				return this.attributes.GetAttributes(8);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(8, value);
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x0002BFDB File Offset: 0x0002A1DB
		// (set) Token: 0x06000D5A RID: 3418 RVA: 0x0002BFED File Offset: 0x0002A1ED
		public bool IsRuntimeSpecialName
		{
			get
			{
				return this.attributes.GetAttributes(4096);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(4096, value);
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x0002C006 File Offset: 0x0002A206
		// (set) Token: 0x06000D5C RID: 3420 RVA: 0x0002C018 File Offset: 0x0002A218
		public bool HasSecurity
		{
			get
			{
				return this.attributes.GetAttributes(16384);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(16384, value);
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000D5D RID: 3421 RVA: 0x0002C031 File Offset: 0x0002A231
		// (set) Token: 0x06000D5E RID: 3422 RVA: 0x0002C040 File Offset: 0x0002A240
		public bool IsIL
		{
			get
			{
				return this.impl_attributes.GetMaskedAttributes(3, 0U);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetMaskedAttributes(3, 0U, value);
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x0002C056 File Offset: 0x0002A256
		// (set) Token: 0x06000D60 RID: 3424 RVA: 0x0002C065 File Offset: 0x0002A265
		public bool IsNative
		{
			get
			{
				return this.impl_attributes.GetMaskedAttributes(3, 1U);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetMaskedAttributes(3, 1U, value);
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000D61 RID: 3425 RVA: 0x0002C07B File Offset: 0x0002A27B
		// (set) Token: 0x06000D62 RID: 3426 RVA: 0x0002C08A File Offset: 0x0002A28A
		public bool IsRuntime
		{
			get
			{
				return this.impl_attributes.GetMaskedAttributes(3, 3U);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetMaskedAttributes(3, 3U, value);
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000D63 RID: 3427 RVA: 0x0002C0A0 File Offset: 0x0002A2A0
		// (set) Token: 0x06000D64 RID: 3428 RVA: 0x0002C0AF File Offset: 0x0002A2AF
		public bool IsUnmanaged
		{
			get
			{
				return this.impl_attributes.GetMaskedAttributes(4, 4U);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetMaskedAttributes(4, 4U, value);
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000D65 RID: 3429 RVA: 0x0002C0C5 File Offset: 0x0002A2C5
		// (set) Token: 0x06000D66 RID: 3430 RVA: 0x0002C0D4 File Offset: 0x0002A2D4
		public bool IsManaged
		{
			get
			{
				return this.impl_attributes.GetMaskedAttributes(4, 0U);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetMaskedAttributes(4, 0U, value);
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000D67 RID: 3431 RVA: 0x0002C0EA File Offset: 0x0002A2EA
		// (set) Token: 0x06000D68 RID: 3432 RVA: 0x0002C0F9 File Offset: 0x0002A2F9
		public bool IsForwardRef
		{
			get
			{
				return this.impl_attributes.GetAttributes(16);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetAttributes(16, value);
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x0002C10F File Offset: 0x0002A30F
		// (set) Token: 0x06000D6A RID: 3434 RVA: 0x0002C121 File Offset: 0x0002A321
		public bool IsPreserveSig
		{
			get
			{
				return this.impl_attributes.GetAttributes(128);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetAttributes(128, value);
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x0002C13A File Offset: 0x0002A33A
		// (set) Token: 0x06000D6C RID: 3436 RVA: 0x0002C14C File Offset: 0x0002A34C
		public bool IsInternalCall
		{
			get
			{
				return this.impl_attributes.GetAttributes(4096);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetAttributes(4096, value);
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x0002C165 File Offset: 0x0002A365
		// (set) Token: 0x06000D6E RID: 3438 RVA: 0x0002C174 File Offset: 0x0002A374
		public bool IsSynchronized
		{
			get
			{
				return this.impl_attributes.GetAttributes(32);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetAttributes(32, value);
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x0002C18A File Offset: 0x0002A38A
		// (set) Token: 0x06000D70 RID: 3440 RVA: 0x0002C198 File Offset: 0x0002A398
		public bool NoInlining
		{
			get
			{
				return this.impl_attributes.GetAttributes(8);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetAttributes(8, value);
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x0002C1AD File Offset: 0x0002A3AD
		// (set) Token: 0x06000D72 RID: 3442 RVA: 0x0002C1BC File Offset: 0x0002A3BC
		public bool NoOptimization
		{
			get
			{
				return this.impl_attributes.GetAttributes(64);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetAttributes(64, value);
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x0002C1D2 File Offset: 0x0002A3D2
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x0002C1E4 File Offset: 0x0002A3E4
		public bool AggressiveInlining
		{
			get
			{
				return this.impl_attributes.GetAttributes(256);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetAttributes(256, value);
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x0002C1FD File Offset: 0x0002A3FD
		// (set) Token: 0x06000D76 RID: 3446 RVA: 0x0002C20F File Offset: 0x0002A40F
		public bool AggressiveOptimization
		{
			get
			{
				return this.impl_attributes.GetAttributes(512);
			}
			set
			{
				this.impl_attributes = this.impl_attributes.SetAttributes(512, value);
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x0002C228 File Offset: 0x0002A428
		// (set) Token: 0x06000D78 RID: 3448 RVA: 0x0002C231 File Offset: 0x0002A431
		public bool IsSetter
		{
			get
			{
				return this.GetSemantics(MethodSemanticsAttributes.Setter);
			}
			set
			{
				this.SetSemantics(MethodSemanticsAttributes.Setter, value);
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x0002C23B File Offset: 0x0002A43B
		// (set) Token: 0x06000D7A RID: 3450 RVA: 0x0002C244 File Offset: 0x0002A444
		public bool IsGetter
		{
			get
			{
				return this.GetSemantics(MethodSemanticsAttributes.Getter);
			}
			set
			{
				this.SetSemantics(MethodSemanticsAttributes.Getter, value);
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x0002C24E File Offset: 0x0002A44E
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x0002C257 File Offset: 0x0002A457
		public bool IsOther
		{
			get
			{
				return this.GetSemantics(MethodSemanticsAttributes.Other);
			}
			set
			{
				this.SetSemantics(MethodSemanticsAttributes.Other, value);
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x0002C261 File Offset: 0x0002A461
		// (set) Token: 0x06000D7E RID: 3454 RVA: 0x0002C26A File Offset: 0x0002A46A
		public bool IsAddOn
		{
			get
			{
				return this.GetSemantics(MethodSemanticsAttributes.AddOn);
			}
			set
			{
				this.SetSemantics(MethodSemanticsAttributes.AddOn, value);
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x0002C274 File Offset: 0x0002A474
		// (set) Token: 0x06000D80 RID: 3456 RVA: 0x0002C27E File Offset: 0x0002A47E
		public bool IsRemoveOn
		{
			get
			{
				return this.GetSemantics(MethodSemanticsAttributes.RemoveOn);
			}
			set
			{
				this.SetSemantics(MethodSemanticsAttributes.RemoveOn, value);
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x0002C289 File Offset: 0x0002A489
		// (set) Token: 0x06000D82 RID: 3458 RVA: 0x0002C293 File Offset: 0x0002A493
		public bool IsFire
		{
			get
			{
				return this.GetSemantics(MethodSemanticsAttributes.Fire);
			}
			set
			{
				this.SetSemantics(MethodSemanticsAttributes.Fire, value);
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x000279B4 File Offset: 0x00025BB4
		// (set) Token: 0x06000D84 RID: 3460 RVA: 0x000279C1 File Offset: 0x00025BC1
		public new TypeDefinition DeclaringType
		{
			get
			{
				return (TypeDefinition)base.DeclaringType;
			}
			set
			{
				base.DeclaringType = value;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x0002C29E File Offset: 0x0002A49E
		public bool IsConstructor
		{
			get
			{
				return this.IsRuntimeSpecialName && this.IsSpecialName && (this.Name == ".cctor" || this.Name == ".ctor");
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsDefinition
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x0002C2D6 File Offset: 0x0002A4D6
		internal MethodDefinition()
		{
			this.token = new MetadataToken(TokenType.Method);
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0002C2EE File Offset: 0x0002A4EE
		public MethodDefinition(string name, MethodAttributes attributes, TypeReference returnType)
			: base(name, returnType)
		{
			this.attributes = (ushort)attributes;
			this.HasThis = !this.IsStatic;
			this.token = new MetadataToken(TokenType.Method);
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x000190F4 File Offset: 0x000172F4
		public override MethodDefinition Resolve()
		{
			return this;
		}

		// Token: 0x040003CA RID: 970
		private ushort attributes;

		// Token: 0x040003CB RID: 971
		private ushort impl_attributes;

		// Token: 0x040003CC RID: 972
		internal volatile bool sem_attrs_ready;

		// Token: 0x040003CD RID: 973
		internal MethodSemanticsAttributes sem_attrs;

		// Token: 0x040003CE RID: 974
		private Collection<CustomAttribute> custom_attributes;

		// Token: 0x040003CF RID: 975
		private Collection<SecurityDeclaration> security_declarations;

		// Token: 0x040003D0 RID: 976
		internal uint rva;

		// Token: 0x040003D1 RID: 977
		internal PInvokeInfo pinvoke;

		// Token: 0x040003D2 RID: 978
		private Collection<MethodReference> overrides;

		// Token: 0x040003D3 RID: 979
		internal MethodBody body;

		// Token: 0x040003D4 RID: 980
		internal MethodDebugInformation debug_info;

		// Token: 0x040003D5 RID: 981
		internal Collection<CustomDebugInformation> custom_infos;
	}
}
