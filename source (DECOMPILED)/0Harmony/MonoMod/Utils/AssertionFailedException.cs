using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils
{
	// Token: 0x0200084B RID: 2123
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class AssertionFailedException : Exception
	{
		// Token: 0x06002B23 RID: 11043 RVA: 0x0008EFE1 File Offset: 0x0008D1E1
		public AssertionFailedException()
		{
			this.Message = "";
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x0008EFFF File Offset: 0x0008D1FF
		[NullableContext(2)]
		public AssertionFailedException(string message)
			: base("Assertion failed! " + message)
		{
			this.Message = message ?? "";
		}

		// Token: 0x06002B25 RID: 11045 RVA: 0x0008F02D File Offset: 0x0008D22D
		public AssertionFailedException([Nullable(2)] string message, Exception innerException)
			: base("Assertion failed! " + message, innerException)
		{
			this.Message = message ?? "";
		}

		// Token: 0x06002B26 RID: 11046 RVA: 0x0008F05C File Offset: 0x0008D25C
		public AssertionFailedException([Nullable(2)] string message, string expression)
			: base("Assertion failed! " + expression + " " + message)
		{
			this.Message = message ?? "";
			this.Expression = expression;
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06002B27 RID: 11047 RVA: 0x0008F097 File Offset: 0x0008D297
		public string Expression { get; } = "";

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06002B28 RID: 11048 RVA: 0x0008F09F File Offset: 0x0008D29F
		public new string Message { get; }

		// Token: 0x04003986 RID: 14726
		private const string AssertFailed = "Assertion failed! ";
	}
}
