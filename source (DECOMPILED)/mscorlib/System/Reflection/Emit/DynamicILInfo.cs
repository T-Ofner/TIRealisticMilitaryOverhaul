using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000351 RID: 849
	[ComVisible(true)]
	public class DynamicILInfo
	{
		// Token: 0x060025BE RID: 9662 RVA: 0x00002111 File Offset: 0x00000311
		internal DynamicILInfo()
		{
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x00088086 File Offset: 0x00086286
		internal DynamicILInfo(DynamicMethod method)
		{
			this.method = method;
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x00088095 File Offset: 0x00086295
		public DynamicMethod DynamicMethod
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public int GetTokenFor(byte[] signature)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060025C2 RID: 9666 RVA: 0x0008809D File Offset: 0x0008629D
		public int GetTokenFor(DynamicMethod method)
		{
			return this.method.GetILGenerator().TokenGenerator.GetToken(method, false);
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x000880B6 File Offset: 0x000862B6
		public int GetTokenFor(RuntimeFieldHandle field)
		{
			return this.method.GetILGenerator().TokenGenerator.GetToken(FieldInfo.GetFieldFromHandle(field), false);
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x000880D4 File Offset: 0x000862D4
		public int GetTokenFor(RuntimeMethodHandle method)
		{
			MethodBase methodFromHandle = MethodBase.GetMethodFromHandle(method);
			return this.method.GetILGenerator().TokenGenerator.GetToken(methodFromHandle, false);
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x00088100 File Offset: 0x00086300
		public int GetTokenFor(RuntimeTypeHandle type)
		{
			Type typeFromHandle = Type.GetTypeFromHandle(type);
			return this.method.GetILGenerator().TokenGenerator.GetToken(typeFromHandle, false);
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x0008812B File Offset: 0x0008632B
		public int GetTokenFor(string literal)
		{
			return this.method.GetILGenerator().TokenGenerator.GetToken(literal);
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public int GetTokenFor(RuntimeMethodHandle method, RuntimeTypeHandle contextType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public int GetTokenFor(RuntimeFieldHandle field, RuntimeTypeHandle contextType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x00088143 File Offset: 0x00086343
		public void SetCode(byte[] code, int maxStackSize)
		{
			if (code == null)
			{
				throw new ArgumentNullException("code");
			}
			this.method.GetILGenerator().SetCode(code, maxStackSize);
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x00088165 File Offset: 0x00086365
		[CLSCompliant(false)]
		public unsafe void SetCode(byte* code, int codeSize, int maxStackSize)
		{
			if (code == null)
			{
				throw new ArgumentNullException("code");
			}
			this.method.GetILGenerator().SetCode(code, codeSize, maxStackSize);
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public void SetExceptions(byte[] exceptions)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x0002126B File Offset: 0x0001F46B
		[CLSCompliant(false)]
		[MonoTODO]
		public unsafe void SetExceptions(byte* exceptions, int exceptionsSize)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public void SetLocalSignature(byte[] localSignature)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x0008818C File Offset: 0x0008638C
		[CLSCompliant(false)]
		public unsafe void SetLocalSignature(byte* localSignature, int signatureSize)
		{
			byte[] array = new byte[signatureSize];
			for (int i = 0; i < signatureSize; i++)
			{
				array[i] = localSignature[i];
			}
		}

		// Token: 0x040013E2 RID: 5090
		private DynamicMethod method;
	}
}
