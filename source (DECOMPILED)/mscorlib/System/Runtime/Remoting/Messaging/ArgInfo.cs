using System;
using System.Reflection;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020007F8 RID: 2040
	internal class ArgInfo
	{
		// Token: 0x060051D3 RID: 20947 RVA: 0x001219D4 File Offset: 0x0011FBD4
		public ArgInfo(MethodBase method, ArgInfoType type)
		{
			this._method = method;
			ParameterInfo[] parameters = this._method.GetParameters();
			this._paramMap = new int[parameters.Length];
			this._inoutArgCount = 0;
			if (type == ArgInfoType.In)
			{
				for (int i = 0; i < parameters.Length; i++)
				{
					if (!parameters[i].ParameterType.IsByRef)
					{
						int[] paramMap = this._paramMap;
						int num = this._inoutArgCount;
						this._inoutArgCount = num + 1;
						paramMap[num] = i;
					}
				}
				return;
			}
			for (int j = 0; j < parameters.Length; j++)
			{
				if (parameters[j].ParameterType.IsByRef || parameters[j].IsOut)
				{
					int[] paramMap2 = this._paramMap;
					int num = this._inoutArgCount;
					this._inoutArgCount = num + 1;
					paramMap2[num] = j;
				}
			}
		}

		// Token: 0x060051D4 RID: 20948 RVA: 0x00121A89 File Offset: 0x0011FC89
		public int GetInOutArgIndex(int inoutArgNum)
		{
			return this._paramMap[inoutArgNum];
		}

		// Token: 0x060051D5 RID: 20949 RVA: 0x00121A93 File Offset: 0x0011FC93
		public virtual string GetInOutArgName(int index)
		{
			return this._method.GetParameters()[this._paramMap[index]].Name;
		}

		// Token: 0x060051D6 RID: 20950 RVA: 0x00121AAE File Offset: 0x0011FCAE
		public int GetInOutArgCount()
		{
			return this._inoutArgCount;
		}

		// Token: 0x060051D7 RID: 20951 RVA: 0x00121AB8 File Offset: 0x0011FCB8
		public object[] GetInOutArgs(object[] args)
		{
			object[] array = new object[this._inoutArgCount];
			for (int i = 0; i < this._inoutArgCount; i++)
			{
				array[i] = args[this._paramMap[i]];
			}
			return array;
		}

		// Token: 0x04002AD5 RID: 10965
		private int[] _paramMap;

		// Token: 0x04002AD6 RID: 10966
		private int _inoutArgCount;

		// Token: 0x04002AD7 RID: 10967
		private MethodBase _method;
	}
}
