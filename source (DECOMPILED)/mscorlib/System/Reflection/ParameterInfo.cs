using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Text;

namespace System.Reflection
{
	// Token: 0x0200033B RID: 827
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_ParameterInfo))]
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public class ParameterInfo : ICustomAttributeProvider, _ParameterInfo, IObjectReference
	{
		// Token: 0x0600245A RID: 9306 RVA: 0x00002111 File Offset: 0x00000311
		protected ParameterInfo()
		{
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x00084124 File Offset: 0x00082324
		public override string ToString()
		{
			Type type = this.ClassImpl;
			while (type.HasElementType)
			{
				type = type.GetElementType();
			}
			string text = ((type.IsPrimitive || this.ClassImpl == typeof(void) || this.ClassImpl.Namespace == this.MemberImpl.DeclaringType.Namespace) ? this.ClassImpl.Name : this.ClassImpl.FullName);
			if (!this.IsRetval)
			{
				text += " ";
				text += this.NameImpl;
			}
			return text;
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x000841C8 File Offset: 0x000823C8
		internal static void FormatParameters(StringBuilder sb, ParameterInfo[] p, CallingConventions callingConvention, bool serialization)
		{
			for (int i = 0; i < p.Length; i++)
			{
				if (i > 0)
				{
					sb.Append(", ");
				}
				Type parameterType = p[i].ParameterType;
				string text = parameterType.FormatTypeName(serialization);
				if (parameterType.IsByRef && !serialization)
				{
					sb.Append(text.TrimEnd(new char[] { '&' }));
					sb.Append(" ByRef");
				}
				else
				{
					sb.Append(text);
				}
			}
			if ((callingConvention & CallingConventions.VarArgs) != (CallingConventions)0)
			{
				if (p.Length != 0)
				{
					sb.Append(", ");
				}
				sb.Append("...");
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x0600245D RID: 9309 RVA: 0x0008425C File Offset: 0x0008245C
		public virtual Type ParameterType
		{
			get
			{
				return this.ClassImpl;
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x0600245E RID: 9310 RVA: 0x00084264 File Offset: 0x00082464
		public virtual ParameterAttributes Attributes
		{
			get
			{
				return this.AttrsImpl;
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x0600245F RID: 9311 RVA: 0x0008426C File Offset: 0x0008246C
		public bool IsIn
		{
			get
			{
				return (this.Attributes & ParameterAttributes.In) > ParameterAttributes.None;
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06002460 RID: 9312 RVA: 0x00084279 File Offset: 0x00082479
		public bool IsLcid
		{
			get
			{
				return (this.Attributes & ParameterAttributes.Lcid) > ParameterAttributes.None;
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06002461 RID: 9313 RVA: 0x00084286 File Offset: 0x00082486
		public bool IsOptional
		{
			get
			{
				return (this.Attributes & ParameterAttributes.Optional) > ParameterAttributes.None;
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06002462 RID: 9314 RVA: 0x00084294 File Offset: 0x00082494
		public bool IsOut
		{
			get
			{
				return (this.Attributes & ParameterAttributes.Out) > ParameterAttributes.None;
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x000842A1 File Offset: 0x000824A1
		public bool IsRetval
		{
			get
			{
				return (this.Attributes & ParameterAttributes.Retval) > ParameterAttributes.None;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06002464 RID: 9316 RVA: 0x000842AE File Offset: 0x000824AE
		public virtual MemberInfo Member
		{
			get
			{
				return this.MemberImpl;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06002465 RID: 9317 RVA: 0x000842B6 File Offset: 0x000824B6
		public virtual string Name
		{
			get
			{
				return this.NameImpl;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06002466 RID: 9318 RVA: 0x000842BE File Offset: 0x000824BE
		public virtual int Position
		{
			get
			{
				return this.PositionImpl;
			}
		}

		// Token: 0x06002467 RID: 9319
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern int GetMetadataToken();

		// Token: 0x06002468 RID: 9320 RVA: 0x000842C8 File Offset: 0x000824C8
		internal object[] GetPseudoCustomAttributes()
		{
			int num = 0;
			if (this.IsIn)
			{
				num++;
			}
			if (this.IsOut)
			{
				num++;
			}
			if (this.IsOptional)
			{
				num++;
			}
			if (this.marshalAs != null)
			{
				num++;
			}
			if (num == 0)
			{
				return null;
			}
			object[] array = new object[num];
			num = 0;
			if (this.IsIn)
			{
				array[num++] = new InAttribute();
			}
			if (this.IsOptional)
			{
				array[num++] = new OptionalAttribute();
			}
			if (this.IsOut)
			{
				array[num++] = new OutAttribute();
			}
			if (this.marshalAs != null)
			{
				array[num++] = this.marshalAs.Copy();
			}
			return array;
		}

		// Token: 0x06002469 RID: 9321
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern Type[] GetTypeModifiers(bool optional);

		// Token: 0x0600246A RID: 9322 RVA: 0x0008436C File Offset: 0x0008256C
		internal object GetDefaultValueImpl()
		{
			return this.DefaultValueImpl;
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x0600246B RID: 9323 RVA: 0x00084374 File Offset: 0x00082574
		public virtual IEnumerable<CustomAttributeData> CustomAttributes
		{
			get
			{
				return this.GetCustomAttributesData();
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x0600246C RID: 9324 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual bool HasDefaultValue
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ParameterInfo.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ParameterInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600246F RID: 9327 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ParameterInfo.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ParameterInfo.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06002471 RID: 9329 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual object DefaultValue
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06002472 RID: 9330 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual object RawDefaultValue
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06002473 RID: 9331 RVA: 0x0008437C File Offset: 0x0008257C
		public virtual int MetadataToken
		{
			get
			{
				return 134217728;
			}
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x00084383 File Offset: 0x00082583
		public virtual object[] GetCustomAttributes(bool inherit)
		{
			return new object[0];
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x00084383 File Offset: 0x00082583
		public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return new object[0];
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecurityCritical]
		public object GetRealObject(StreamingContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsDefined(Type attributeType, bool inherit)
		{
			return false;
		}

		// Token: 0x06002478 RID: 9336 RVA: 0x0008438B File Offset: 0x0008258B
		public virtual Type[] GetRequiredCustomModifiers()
		{
			return new Type[0];
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x0008438B File Offset: 0x0008258B
		public virtual Type[] GetOptionalCustomModifiers()
		{
			return new Type[0];
		}

		// Token: 0x0600247A RID: 9338 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual IList<CustomAttributeData> GetCustomAttributesData()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600247B RID: 9339 RVA: 0x00084393 File Offset: 0x00082593
		internal static ParameterInfo New(ParameterBuilder pb, Type type, MemberInfo member, int position)
		{
			return new MonoParameterInfo(pb, type, member, position);
		}

		// Token: 0x0600247C RID: 9340 RVA: 0x0008439E File Offset: 0x0008259E
		internal static ParameterInfo New(ParameterInfo pinfo, Type type, MemberInfo member, int position)
		{
			return new MonoParameterInfo(pinfo, type, member, position);
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x000843A9 File Offset: 0x000825A9
		internal static ParameterInfo New(ParameterInfo pinfo, MemberInfo member)
		{
			return new MonoParameterInfo(pinfo, member);
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x000843B2 File Offset: 0x000825B2
		internal static ParameterInfo New(Type type, MemberInfo member, MarshalAsAttribute marshalAs)
		{
			return new MonoParameterInfo(type, member, marshalAs);
		}

		// Token: 0x04001367 RID: 4967
		protected Type ClassImpl;

		// Token: 0x04001368 RID: 4968
		protected object DefaultValueImpl;

		// Token: 0x04001369 RID: 4969
		protected MemberInfo MemberImpl;

		// Token: 0x0400136A RID: 4970
		protected string NameImpl;

		// Token: 0x0400136B RID: 4971
		protected int PositionImpl;

		// Token: 0x0400136C RID: 4972
		protected ParameterAttributes AttrsImpl;

		// Token: 0x0400136D RID: 4973
		internal MarshalAsAttribute marshalAs;
	}
}
