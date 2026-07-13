using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000255 RID: 597
	internal abstract class MethodSpecification : MethodReference
	{
		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x0002CA89 File Offset: 0x0002AC89
		public MethodReference ElementMethod
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x0002CA91 File Offset: 0x0002AC91
		// (set) Token: 0x06000DCB RID: 3531 RVA: 0x00019722 File Offset: 0x00017922
		public override string Name
		{
			get
			{
				return this.method.Name;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0002CA9E File Offset: 0x0002AC9E
		// (set) Token: 0x06000DCD RID: 3533 RVA: 0x00019722 File Offset: 0x00017922
		public override MethodCallingConvention CallingConvention
		{
			get
			{
				return this.method.CallingConvention;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x0002CAAB File Offset: 0x0002ACAB
		// (set) Token: 0x06000DCF RID: 3535 RVA: 0x00019722 File Offset: 0x00017922
		public override bool HasThis
		{
			get
			{
				return this.method.HasThis;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x0002CAB8 File Offset: 0x0002ACB8
		// (set) Token: 0x06000DD1 RID: 3537 RVA: 0x00019722 File Offset: 0x00017922
		public override bool ExplicitThis
		{
			get
			{
				return this.method.ExplicitThis;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x0002CAC5 File Offset: 0x0002ACC5
		// (set) Token: 0x06000DD3 RID: 3539 RVA: 0x00019722 File Offset: 0x00017922
		public override MethodReturnType MethodReturnType
		{
			get
			{
				return this.method.MethodReturnType;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x0002CAD2 File Offset: 0x0002ACD2
		// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x00019722 File Offset: 0x00017922
		public override TypeReference DeclaringType
		{
			get
			{
				return this.method.DeclaringType;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x0002CADF File Offset: 0x0002ACDF
		public override ModuleDefinition Module
		{
			get
			{
				return this.method.Module;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0002CAEC File Offset: 0x0002ACEC
		public override bool HasParameters
		{
			get
			{
				return this.method.HasParameters;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x0002CAF9 File Offset: 0x0002ACF9
		public override Collection<ParameterDefinition> Parameters
		{
			get
			{
				return this.method.Parameters;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0002CB06 File Offset: 0x0002AD06
		public override bool ContainsGenericParameter
		{
			get
			{
				return this.method.ContainsGenericParameter;
			}
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0002CB13 File Offset: 0x0002AD13
		internal MethodSpecification(MethodReference method)
		{
			Mixin.CheckMethod(method);
			this.method = method;
			this.token = new MetadataToken(TokenType.MethodSpec);
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0002CB38 File Offset: 0x0002AD38
		public sealed override MethodReference GetElementMethod()
		{
			return this.method.GetElementMethod();
		}

		// Token: 0x04000400 RID: 1024
		private readonly MethodReference method;
	}
}
