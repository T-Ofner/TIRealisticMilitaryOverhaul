using System;
using System.Text;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x0200020C RID: 524
	internal sealed class CallSite : IMethodSignature, IMetadataTokenProvider
	{
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x00027154 File Offset: 0x00025354
		// (set) Token: 0x06000ABF RID: 2751 RVA: 0x00027161 File Offset: 0x00025361
		public bool HasThis
		{
			get
			{
				return this.signature.HasThis;
			}
			set
			{
				this.signature.HasThis = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x0002716F File Offset: 0x0002536F
		// (set) Token: 0x06000AC1 RID: 2753 RVA: 0x0002717C File Offset: 0x0002537C
		public bool ExplicitThis
		{
			get
			{
				return this.signature.ExplicitThis;
			}
			set
			{
				this.signature.ExplicitThis = value;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x0002718A File Offset: 0x0002538A
		// (set) Token: 0x06000AC3 RID: 2755 RVA: 0x00027197 File Offset: 0x00025397
		public MethodCallingConvention CallingConvention
		{
			get
			{
				return this.signature.CallingConvention;
			}
			set
			{
				this.signature.CallingConvention = value;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x000271A5 File Offset: 0x000253A5
		public bool HasParameters
		{
			get
			{
				return this.signature.HasParameters;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x000271B2 File Offset: 0x000253B2
		public Collection<ParameterDefinition> Parameters
		{
			get
			{
				return this.signature.Parameters;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x000271BF File Offset: 0x000253BF
		// (set) Token: 0x06000AC7 RID: 2759 RVA: 0x000271D1 File Offset: 0x000253D1
		public TypeReference ReturnType
		{
			get
			{
				return this.signature.MethodReturnType.ReturnType;
			}
			set
			{
				this.signature.MethodReturnType.ReturnType = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x000271E4 File Offset: 0x000253E4
		public MethodReturnType MethodReturnType
		{
			get
			{
				return this.signature.MethodReturnType;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x000271F1 File Offset: 0x000253F1
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x00019722 File Offset: 0x00017922
		public string Name
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x000271F1 File Offset: 0x000253F1
		// (set) Token: 0x06000ACC RID: 2764 RVA: 0x00019722 File Offset: 0x00017922
		public string Namespace
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x000271F8 File Offset: 0x000253F8
		public ModuleDefinition Module
		{
			get
			{
				return this.ReturnType.Module;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x00027205 File Offset: 0x00025405
		public IMetadataScope Scope
		{
			get
			{
				return this.signature.ReturnType.Scope;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00027217 File Offset: 0x00025417
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x00027224 File Offset: 0x00025424
		public MetadataToken MetadataToken
		{
			get
			{
				return this.signature.token;
			}
			set
			{
				this.signature.token = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x00027234 File Offset: 0x00025434
		public string FullName
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(this.ReturnType.FullName);
				this.MethodSignatureFullName(stringBuilder);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00027266 File Offset: 0x00025466
		internal CallSite()
		{
			this.signature = new MethodReference();
			this.signature.token = new MetadataToken(TokenType.Signature, 0);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0002728F File Offset: 0x0002548F
		public CallSite(TypeReference returnType)
			: this()
		{
			if (returnType == null)
			{
				throw new ArgumentNullException("returnType");
			}
			this.signature.ReturnType = returnType;
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x000272B1 File Offset: 0x000254B1
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x040002FC RID: 764
		private readonly MethodReference signature;
	}
}
