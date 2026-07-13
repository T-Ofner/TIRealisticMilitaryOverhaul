using System;
using System.Text;
using Mono.Cecil.Metadata;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x0200021E RID: 542
	internal sealed class FunctionPointerType : TypeSpecification, IMethodSignature, IMetadataTokenProvider
	{
		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x000286DD File Offset: 0x000268DD
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x000286EA File Offset: 0x000268EA
		public bool HasThis
		{
			get
			{
				return this.function.HasThis;
			}
			set
			{
				this.function.HasThis = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x000286F8 File Offset: 0x000268F8
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x00028705 File Offset: 0x00026905
		public bool ExplicitThis
		{
			get
			{
				return this.function.ExplicitThis;
			}
			set
			{
				this.function.ExplicitThis = value;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x00028713 File Offset: 0x00026913
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x00028720 File Offset: 0x00026920
		public MethodCallingConvention CallingConvention
		{
			get
			{
				return this.function.CallingConvention;
			}
			set
			{
				this.function.CallingConvention = value;
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x0002872E File Offset: 0x0002692E
		public bool HasParameters
		{
			get
			{
				return this.function.HasParameters;
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x0002873B File Offset: 0x0002693B
		public Collection<ParameterDefinition> Parameters
		{
			get
			{
				return this.function.Parameters;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x00028748 File Offset: 0x00026948
		// (set) Token: 0x06000BB6 RID: 2998 RVA: 0x0002875A File Offset: 0x0002695A
		public TypeReference ReturnType
		{
			get
			{
				return this.function.MethodReturnType.ReturnType;
			}
			set
			{
				this.function.MethodReturnType.ReturnType = value;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x0002876D File Offset: 0x0002696D
		public MethodReturnType MethodReturnType
		{
			get
			{
				return this.function.MethodReturnType;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x0002877A File Offset: 0x0002697A
		// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x00019722 File Offset: 0x00017922
		public override string Name
		{
			get
			{
				return this.function.Name;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x000271F1 File Offset: 0x000253F1
		// (set) Token: 0x06000BBB RID: 3003 RVA: 0x00019722 File Offset: 0x00017922
		public override string Namespace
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

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000BBC RID: 3004 RVA: 0x00028787 File Offset: 0x00026987
		public override ModuleDefinition Module
		{
			get
			{
				return this.ReturnType.Module;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x00028794 File Offset: 0x00026994
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x00019722 File Offset: 0x00017922
		public override IMetadataScope Scope
		{
			get
			{
				return this.function.ReturnType.Scope;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsFunctionPointer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x000287A6 File Offset: 0x000269A6
		public override bool ContainsGenericParameter
		{
			get
			{
				return this.function.ContainsGenericParameter;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x000287B4 File Offset: 0x000269B4
		public override string FullName
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(this.function.Name);
				stringBuilder.Append(" ");
				stringBuilder.Append(this.function.ReturnType.FullName);
				stringBuilder.Append(" *");
				this.MethodSignatureFullName(stringBuilder);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00028815 File Offset: 0x00026A15
		public FunctionPointerType()
			: base(null)
		{
			this.function = new MethodReference();
			this.function.Name = "method";
			this.etype = Mono.Cecil.Metadata.ElementType.FnPtr;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00028841 File Offset: 0x00026A41
		public override TypeDefinition Resolve()
		{
			return null;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x000190F4 File Offset: 0x000172F4
		public override TypeReference GetElementType()
		{
			return this;
		}

		// Token: 0x04000346 RID: 838
		private readonly MethodReference function;
	}
}
