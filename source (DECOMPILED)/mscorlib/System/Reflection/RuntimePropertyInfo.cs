using System;
using System.Runtime.Serialization;
using System.Text;

namespace System.Reflection
{
	// Token: 0x02000336 RID: 822
	internal abstract class RuntimePropertyInfo : PropertyInfo, ISerializable
	{
		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06002429 RID: 9257 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal BindingFlags BindingFlags
		{
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x0600242A RID: 9258 RVA: 0x00083ABE File Offset: 0x00081CBE
		public override Module Module
		{
			get
			{
				return this.GetRuntimeModule();
			}
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x000825DA File Offset: 0x000807DA
		internal RuntimeType GetDeclaringTypeInternal()
		{
			return (RuntimeType)this.DeclaringType;
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x0600242C RID: 9260 RVA: 0x000825E7 File Offset: 0x000807E7
		private RuntimeType ReflectedTypeInternal
		{
			get
			{
				return (RuntimeType)this.ReflectedType;
			}
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x00083AC6 File Offset: 0x00081CC6
		internal RuntimeModule GetRuntimeModule()
		{
			return this.GetDeclaringTypeInternal().GetRuntimeModule();
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x00083AD3 File Offset: 0x00081CD3
		public override string ToString()
		{
			return this.FormatNameAndSig(false);
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x00083ADC File Offset: 0x00081CDC
		private string FormatNameAndSig(bool serialization)
		{
			StringBuilder stringBuilder = new StringBuilder(this.PropertyType.FormatTypeName(serialization));
			stringBuilder.Append(" ");
			stringBuilder.Append(this.Name);
			ParameterInfo[] indexParameters = this.GetIndexParameters();
			if (indexParameters.Length != 0)
			{
				stringBuilder.Append(" [");
				ParameterInfo.FormatParameters(stringBuilder, indexParameters, (CallingConventions)0, serialization);
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x00083B46 File Offset: 0x00081D46
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			MemberInfoSerializationHolder.GetSerializationInfo(info, this.Name, this.ReflectedTypeInternal, this.ToString(), this.SerializationToString(), MemberTypes.Property, null);
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x00083B77 File Offset: 0x00081D77
		internal string SerializationToString()
		{
			return this.FormatNameAndSig(true);
		}
	}
}
