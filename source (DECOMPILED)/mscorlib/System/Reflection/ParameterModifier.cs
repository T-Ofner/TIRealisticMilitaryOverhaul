using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002FA RID: 762
	[ComVisible(true)]
	[Serializable]
	public struct ParameterModifier
	{
		// Token: 0x060020FF RID: 8447 RVA: 0x0007F089 File Offset: 0x0007D289
		public ParameterModifier(int parameterCount)
		{
			if (parameterCount <= 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Must specify one or more parameters."));
			}
			this._byRef = new bool[parameterCount];
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06002100 RID: 8448 RVA: 0x0007F0AB File Offset: 0x0007D2AB
		internal bool[] IsByRefArray
		{
			get
			{
				return this._byRef;
			}
		}

		// Token: 0x170004BE RID: 1214
		public bool this[int index]
		{
			get
			{
				return this._byRef[index];
			}
			set
			{
				this._byRef[index] = value;
			}
		}

		// Token: 0x040012A0 RID: 4768
		private bool[] _byRef;
	}
}
