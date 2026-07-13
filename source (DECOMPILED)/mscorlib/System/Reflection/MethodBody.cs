using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x0200031D RID: 797
	[ComVisible(true)]
	[StructLayout(LayoutKind.Sequential)]
	public class MethodBody
	{
		// Token: 0x060022E7 RID: 8935 RVA: 0x00002111 File Offset: 0x00000311
		protected MethodBody()
		{
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060022E8 RID: 8936 RVA: 0x000820E4 File Offset: 0x000802E4
		public virtual IList<ExceptionHandlingClause> ExceptionHandlingClauses
		{
			get
			{
				return Array.AsReadOnly<ExceptionHandlingClause>(this.clauses);
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060022E9 RID: 8937 RVA: 0x000820F1 File Offset: 0x000802F1
		public virtual IList<LocalVariableInfo> LocalVariables
		{
			get
			{
				return Array.AsReadOnly<LocalVariableInfo>(this.locals);
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060022EA RID: 8938 RVA: 0x000820FE File Offset: 0x000802FE
		public virtual bool InitLocals
		{
			get
			{
				return this.init_locals;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060022EB RID: 8939 RVA: 0x00082106 File Offset: 0x00080306
		public virtual int LocalSignatureMetadataToken
		{
			get
			{
				return this.sig_token;
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x060022EC RID: 8940 RVA: 0x0008210E File Offset: 0x0008030E
		public virtual int MaxStackSize
		{
			get
			{
				return this.max_stack;
			}
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x00082116 File Offset: 0x00080316
		public virtual byte[] GetILAsByteArray()
		{
			return this.il;
		}

		// Token: 0x04001327 RID: 4903
		private ExceptionHandlingClause[] clauses;

		// Token: 0x04001328 RID: 4904
		private LocalVariableInfo[] locals;

		// Token: 0x04001329 RID: 4905
		private byte[] il;

		// Token: 0x0400132A RID: 4906
		private bool init_locals;

		// Token: 0x0400132B RID: 4907
		private int sig_token;

		// Token: 0x0400132C RID: 4908
		private int max_stack;
	}
}
