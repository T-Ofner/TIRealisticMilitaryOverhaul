using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Reflection
{
	// Token: 0x02000310 RID: 784
	[ComVisible(true)]
	[Serializable]
	public class CustomAttributeData
	{
		// Token: 0x06002255 RID: 8789 RVA: 0x00002111 File Offset: 0x00000311
		protected CustomAttributeData()
		{
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x00081363 File Offset: 0x0007F563
		internal CustomAttributeData(ConstructorInfo ctorInfo, Assembly assembly, IntPtr data, uint data_length)
		{
			this.ctorInfo = ctorInfo;
			this.lazyData = new CustomAttributeData.LazyCAttrData();
			this.lazyData.assembly = assembly;
			this.lazyData.data = data;
			this.lazyData.data_length = data_length;
		}

		// Token: 0x06002257 RID: 8791
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void ResolveArgumentsInternal(ConstructorInfo ctor, Assembly assembly, IntPtr data, uint data_length, out object[] ctorArgs, out object[] namedArgs);

		// Token: 0x06002258 RID: 8792 RVA: 0x000813A4 File Offset: 0x0007F5A4
		private void ResolveArguments()
		{
			if (this.lazyData == null)
			{
				return;
			}
			object[] array;
			object[] array2;
			CustomAttributeData.ResolveArgumentsInternal(this.ctorInfo, this.lazyData.assembly, this.lazyData.data, this.lazyData.data_length, out array, out array2);
			this.ctorArgs = Array.AsReadOnly<CustomAttributeTypedArgument>((array != null) ? CustomAttributeData.UnboxValues<CustomAttributeTypedArgument>(array) : EmptyArray<CustomAttributeTypedArgument>.Value);
			this.namedArgs = Array.AsReadOnly<CustomAttributeNamedArgument>((array2 != null) ? CustomAttributeData.UnboxValues<CustomAttributeNamedArgument>(array2) : EmptyArray<CustomAttributeNamedArgument>.Value);
			this.lazyData = null;
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06002259 RID: 8793 RVA: 0x00081427 File Offset: 0x0007F627
		[ComVisible(true)]
		public virtual ConstructorInfo Constructor
		{
			get
			{
				return this.ctorInfo;
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x0600225A RID: 8794 RVA: 0x0008142F File Offset: 0x0007F62F
		[ComVisible(true)]
		public virtual IList<CustomAttributeTypedArgument> ConstructorArguments
		{
			get
			{
				this.ResolveArguments();
				return this.ctorArgs;
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x0600225B RID: 8795 RVA: 0x0008143D File Offset: 0x0007F63D
		public virtual IList<CustomAttributeNamedArgument> NamedArguments
		{
			get
			{
				this.ResolveArguments();
				return this.namedArgs;
			}
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x0008144B File Offset: 0x0007F64B
		public static IList<CustomAttributeData> GetCustomAttributes(Assembly target)
		{
			return MonoCustomAttrs.GetCustomAttributesData(target);
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x0008144B File Offset: 0x0007F64B
		public static IList<CustomAttributeData> GetCustomAttributes(MemberInfo target)
		{
			return MonoCustomAttrs.GetCustomAttributesData(target);
		}

		// Token: 0x0600225E RID: 8798 RVA: 0x0008144B File Offset: 0x0007F64B
		internal static IList<CustomAttributeData> GetCustomAttributesInternal(RuntimeType target)
		{
			return MonoCustomAttrs.GetCustomAttributesData(target);
		}

		// Token: 0x0600225F RID: 8799 RVA: 0x0008144B File Offset: 0x0007F64B
		public static IList<CustomAttributeData> GetCustomAttributes(Module target)
		{
			return MonoCustomAttrs.GetCustomAttributesData(target);
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x0008144B File Offset: 0x0007F64B
		public static IList<CustomAttributeData> GetCustomAttributes(ParameterInfo target)
		{
			return MonoCustomAttrs.GetCustomAttributesData(target);
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06002261 RID: 8801 RVA: 0x00081453 File Offset: 0x0007F653
		public Type AttributeType
		{
			get
			{
				return this.ctorInfo.DeclaringType;
			}
		}

		// Token: 0x06002262 RID: 8802 RVA: 0x00081460 File Offset: 0x0007F660
		public override string ToString()
		{
			this.ResolveArguments();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[" + this.ctorInfo.DeclaringType.FullName + "(");
			for (int i = 0; i < this.ctorArgs.Count; i++)
			{
				stringBuilder.Append(this.ctorArgs[i].ToString());
				if (i + 1 < this.ctorArgs.Count)
				{
					stringBuilder.Append(", ");
				}
			}
			if (this.namedArgs.Count > 0)
			{
				stringBuilder.Append(", ");
			}
			for (int j = 0; j < this.namedArgs.Count; j++)
			{
				stringBuilder.Append(this.namedArgs[j].ToString());
				if (j + 1 < this.namedArgs.Count)
				{
					stringBuilder.Append(", ");
				}
			}
			stringBuilder.AppendFormat(")]", Array.Empty<object>());
			return stringBuilder.ToString();
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x00081578 File Offset: 0x0007F778
		private static T[] UnboxValues<T>(object[] values)
		{
			T[] array = new T[values.Length];
			for (int i = 0; i < values.Length; i++)
			{
				array[i] = (T)((object)values[i]);
			}
			return array;
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x000815AC File Offset: 0x0007F7AC
		public override bool Equals(object obj)
		{
			CustomAttributeData customAttributeData = obj as CustomAttributeData;
			if (customAttributeData == null || customAttributeData.ctorInfo != this.ctorInfo || customAttributeData.ctorArgs.Count != this.ctorArgs.Count || customAttributeData.namedArgs.Count != this.namedArgs.Count)
			{
				return false;
			}
			for (int i = 0; i < this.ctorArgs.Count; i++)
			{
				if (this.ctorArgs[i].Equals(customAttributeData.ctorArgs[i]))
				{
					return false;
				}
			}
			for (int j = 0; j < this.namedArgs.Count; j++)
			{
				bool flag = false;
				for (int k = 0; k < customAttributeData.namedArgs.Count; k++)
				{
					if (this.namedArgs[j].Equals(customAttributeData.namedArgs[k]))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x000816BC File Offset: 0x0007F8BC
		public override int GetHashCode()
		{
			int num = ((this.ctorInfo == null) ? 13 : (this.ctorInfo.GetHashCode() << 16));
			if (this.ctorArgs != null)
			{
				for (int i = 0; i < this.ctorArgs.Count; i++)
				{
					num += num ^ (7 + this.ctorArgs[i].GetHashCode() << i * 4);
				}
			}
			if (this.namedArgs != null)
			{
				for (int j = 0; j < this.namedArgs.Count; j++)
				{
					num += this.namedArgs[j].GetHashCode() << 5;
				}
			}
			return num;
		}

		// Token: 0x0400130C RID: 4876
		private ConstructorInfo ctorInfo;

		// Token: 0x0400130D RID: 4877
		private IList<CustomAttributeTypedArgument> ctorArgs;

		// Token: 0x0400130E RID: 4878
		private IList<CustomAttributeNamedArgument> namedArgs;

		// Token: 0x0400130F RID: 4879
		private CustomAttributeData.LazyCAttrData lazyData;

		// Token: 0x02000311 RID: 785
		private class LazyCAttrData
		{
			// Token: 0x04001310 RID: 4880
			internal Assembly assembly;

			// Token: 0x04001311 RID: 4881
			internal IntPtr data;

			// Token: 0x04001312 RID: 4882
			internal uint data_length;
		}
	}
}
