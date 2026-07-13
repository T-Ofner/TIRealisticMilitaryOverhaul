using System;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000314 RID: 788
	[ComVisible(true)]
	[Serializable]
	public struct CustomAttributeTypedArgument
	{
		// Token: 0x06002276 RID: 8822 RVA: 0x000818B8 File Offset: 0x0007FAB8
		public CustomAttributeTypedArgument(Type argumentType, object value)
		{
			if (argumentType == null)
			{
				throw new ArgumentNullException("argumentType");
			}
			this.argumentType = argumentType;
			this.value = value;
			if (value is Array)
			{
				Array array = (Array)value;
				Type elementType = array.GetType().GetElementType();
				CustomAttributeTypedArgument[] array2 = new CustomAttributeTypedArgument[array.GetLength(0)];
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = new CustomAttributeTypedArgument(elementType, array.GetValue(i));
				}
				this.value = new ReadOnlyCollection<CustomAttributeTypedArgument>(array2);
			}
		}

		// Token: 0x06002277 RID: 8823 RVA: 0x0008193D File Offset: 0x0007FB3D
		public CustomAttributeTypedArgument(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.argumentType = value.GetType();
			this.value = value;
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06002278 RID: 8824 RVA: 0x00081960 File Offset: 0x0007FB60
		public Type ArgumentType
		{
			get
			{
				return this.argumentType;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06002279 RID: 8825 RVA: 0x00081968 File Offset: 0x0007FB68
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x00081970 File Offset: 0x0007FB70
		public override string ToString()
		{
			string text = ((this.value != null) ? this.value.ToString() : string.Empty);
			if (this.argumentType == typeof(string))
			{
				return "\"" + text + "\"";
			}
			if (this.argumentType == typeof(Type))
			{
				return "typeof (" + text + ")";
			}
			if (this.argumentType.IsEnum)
			{
				return "(" + this.argumentType.Name + ")" + text;
			}
			return text;
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x00081A14 File Offset: 0x0007FC14
		public override bool Equals(object obj)
		{
			if (!(obj is CustomAttributeTypedArgument))
			{
				return false;
			}
			CustomAttributeTypedArgument customAttributeTypedArgument = (CustomAttributeTypedArgument)obj;
			if (!(customAttributeTypedArgument.argumentType == this.argumentType) || this.value == null)
			{
				return customAttributeTypedArgument.value == null;
			}
			return this.value.Equals(customAttributeTypedArgument.value);
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x00081A68 File Offset: 0x0007FC68
		public override int GetHashCode()
		{
			return (this.argumentType.GetHashCode() << 16) + ((this.value != null) ? this.value.GetHashCode() : 0);
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x00081A8F File Offset: 0x0007FC8F
		public static bool operator ==(CustomAttributeTypedArgument left, CustomAttributeTypedArgument right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x00081AA4 File Offset: 0x0007FCA4
		public static bool operator !=(CustomAttributeTypedArgument left, CustomAttributeTypedArgument right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001315 RID: 4885
		private Type argumentType;

		// Token: 0x04001316 RID: 4886
		private object value;
	}
}
