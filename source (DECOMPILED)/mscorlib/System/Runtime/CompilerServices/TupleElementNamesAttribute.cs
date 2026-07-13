using System;
using System.Collections.Generic;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200083A RID: 2106
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	[CLSCompliant(false)]
	public sealed class TupleElementNamesAttribute : Attribute
	{
		// Token: 0x060053AC RID: 21420 RVA: 0x00125FA8 File Offset: 0x001241A8
		public TupleElementNamesAttribute(string[] transformNames)
		{
			if (transformNames == null)
			{
				throw new ArgumentNullException("transformNames");
			}
			this._transformNames = transformNames;
		}

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x060053AD RID: 21421 RVA: 0x00125FC5 File Offset: 0x001241C5
		public IList<string> TransformNames
		{
			get
			{
				return this._transformNames;
			}
		}

		// Token: 0x04002B83 RID: 11139
		private readonly string[] _transformNames;
	}
}
