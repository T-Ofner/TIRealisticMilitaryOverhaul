using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x020006EF RID: 1775
	[ComVisible(true)]
	public sealed class SerializationInfo
	{
		// Token: 0x06004ABF RID: 19135 RVA: 0x0010BA06 File Offset: 0x00109C06
		[CLSCompliant(false)]
		public SerializationInfo(Type type, IFormatterConverter converter)
			: this(type, converter, false)
		{
		}

		// Token: 0x06004AC0 RID: 19136 RVA: 0x0010BA14 File Offset: 0x00109C14
		[CLSCompliant(false)]
		public SerializationInfo(Type type, IFormatterConverter converter, bool requireSameTokenInPartialTrust)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (converter == null)
			{
				throw new ArgumentNullException("converter");
			}
			this.objectType = type;
			this.m_fullTypeName = type.FullName;
			this.m_assemName = type.Module.Assembly.FullName;
			this.m_members = new string[4];
			this.m_data = new object[4];
			this.m_types = new Type[4];
			this.m_nameToIndex = new Dictionary<string, int>();
			this.m_converter = converter;
			this.requireSameTokenInPartialTrust = requireSameTokenInPartialTrust;
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06004AC1 RID: 19137 RVA: 0x0010BAA9 File Offset: 0x00109CA9
		// (set) Token: 0x06004AC2 RID: 19138 RVA: 0x0010BAB1 File Offset: 0x00109CB1
		public string FullTypeName
		{
			get
			{
				return this.m_fullTypeName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_fullTypeName = value;
				this.isFullTypeNameSetExplicit = true;
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06004AC3 RID: 19139 RVA: 0x0010BACF File Offset: 0x00109CCF
		// (set) Token: 0x06004AC4 RID: 19140 RVA: 0x0010BAD7 File Offset: 0x00109CD7
		public string AssemblyName
		{
			get
			{
				return this.m_assemName;
			}
			[SecuritySafeCritical]
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.requireSameTokenInPartialTrust)
				{
					SerializationInfo.DemandForUnsafeAssemblyNameAssignments(this.m_assemName, value);
				}
				this.m_assemName = value;
				this.isAssemblyNameSetExplicit = true;
			}
		}

		// Token: 0x06004AC5 RID: 19141 RVA: 0x0010BB0C File Offset: 0x00109D0C
		[SecuritySafeCritical]
		public void SetType(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (this.requireSameTokenInPartialTrust)
			{
				SerializationInfo.DemandForUnsafeAssemblyNameAssignments(this.ObjectType.Assembly.FullName, type.Assembly.FullName);
			}
			if (this.objectType != type)
			{
				this.objectType = type;
				this.m_fullTypeName = type.FullName;
				this.m_assemName = type.Module.Assembly.FullName;
				this.isFullTypeNameSetExplicit = false;
				this.isAssemblyNameSetExplicit = false;
			}
		}

		// Token: 0x06004AC6 RID: 19142 RVA: 0x0010BB90 File Offset: 0x00109D90
		private static bool Compare(byte[] a, byte[] b)
		{
			if (a == null || b == null || a.Length == 0 || b.Length == 0 || a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06004AC7 RID: 19143 RVA: 0x0010BBCE File Offset: 0x00109DCE
		[SecuritySafeCritical]
		internal static void DemandForUnsafeAssemblyNameAssignments(string originalAssemblyName, string newAssemblyName)
		{
			SerializationInfo.IsAssemblyNameAssignmentSafe(originalAssemblyName, newAssemblyName);
		}

		// Token: 0x06004AC8 RID: 19144 RVA: 0x0010BBD8 File Offset: 0x00109DD8
		internal static bool IsAssemblyNameAssignmentSafe(string originalAssemblyName, string newAssemblyName)
		{
			if (originalAssemblyName == newAssemblyName)
			{
				return true;
			}
			AssemblyName assemblyName = new AssemblyName(originalAssemblyName);
			AssemblyName assemblyName2 = new AssemblyName(newAssemblyName);
			return !string.Equals(assemblyName2.Name, "mscorlib", StringComparison.OrdinalIgnoreCase) && !string.Equals(assemblyName2.Name, "mscorlib.dll", StringComparison.OrdinalIgnoreCase) && SerializationInfo.Compare(assemblyName.GetPublicKeyToken(), assemblyName2.GetPublicKeyToken());
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06004AC9 RID: 19145 RVA: 0x0010BC37 File Offset: 0x00109E37
		public int MemberCount
		{
			get
			{
				return this.m_currMember;
			}
		}

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06004ACA RID: 19146 RVA: 0x0010BC3F File Offset: 0x00109E3F
		public Type ObjectType
		{
			get
			{
				return this.objectType;
			}
		}

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06004ACB RID: 19147 RVA: 0x0010BC47 File Offset: 0x00109E47
		public bool IsFullTypeNameSetExplicit
		{
			get
			{
				return this.isFullTypeNameSetExplicit;
			}
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06004ACC RID: 19148 RVA: 0x0010BC4F File Offset: 0x00109E4F
		public bool IsAssemblyNameSetExplicit
		{
			get
			{
				return this.isAssemblyNameSetExplicit;
			}
		}

		// Token: 0x06004ACD RID: 19149 RVA: 0x0010BC57 File Offset: 0x00109E57
		public SerializationInfoEnumerator GetEnumerator()
		{
			return new SerializationInfoEnumerator(this.m_members, this.m_data, this.m_types, this.m_currMember);
		}

		// Token: 0x06004ACE RID: 19150 RVA: 0x0010BC78 File Offset: 0x00109E78
		private void ExpandArrays()
		{
			int num = this.m_currMember * 2;
			if (num < this.m_currMember && 2147483647 > this.m_currMember)
			{
				num = int.MaxValue;
			}
			string[] array = new string[num];
			object[] array2 = new object[num];
			Type[] array3 = new Type[num];
			Array.Copy(this.m_members, array, this.m_currMember);
			Array.Copy(this.m_data, array2, this.m_currMember);
			Array.Copy(this.m_types, array3, this.m_currMember);
			this.m_members = array;
			this.m_data = array2;
			this.m_types = array3;
		}

		// Token: 0x06004ACF RID: 19151 RVA: 0x0010BD0A File Offset: 0x00109F0A
		public void AddValue(string name, object value, Type type)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.AddValueInternal(name, value, type);
		}

		// Token: 0x06004AD0 RID: 19152 RVA: 0x0010BD31 File Offset: 0x00109F31
		public void AddValue(string name, object value)
		{
			if (value == null)
			{
				this.AddValue(name, value, typeof(object));
				return;
			}
			this.AddValue(name, value, value.GetType());
		}

		// Token: 0x06004AD1 RID: 19153 RVA: 0x0010BD57 File Offset: 0x00109F57
		public void AddValue(string name, bool value)
		{
			this.AddValue(name, value, typeof(bool));
		}

		// Token: 0x06004AD2 RID: 19154 RVA: 0x0010BD70 File Offset: 0x00109F70
		public void AddValue(string name, char value)
		{
			this.AddValue(name, value, typeof(char));
		}

		// Token: 0x06004AD3 RID: 19155 RVA: 0x0010BD89 File Offset: 0x00109F89
		[CLSCompliant(false)]
		public void AddValue(string name, sbyte value)
		{
			this.AddValue(name, value, typeof(sbyte));
		}

		// Token: 0x06004AD4 RID: 19156 RVA: 0x0010BDA2 File Offset: 0x00109FA2
		public void AddValue(string name, byte value)
		{
			this.AddValue(name, value, typeof(byte));
		}

		// Token: 0x06004AD5 RID: 19157 RVA: 0x0010BDBB File Offset: 0x00109FBB
		public void AddValue(string name, short value)
		{
			this.AddValue(name, value, typeof(short));
		}

		// Token: 0x06004AD6 RID: 19158 RVA: 0x0010BDD4 File Offset: 0x00109FD4
		[CLSCompliant(false)]
		public void AddValue(string name, ushort value)
		{
			this.AddValue(name, value, typeof(ushort));
		}

		// Token: 0x06004AD7 RID: 19159 RVA: 0x0010BDED File Offset: 0x00109FED
		public void AddValue(string name, int value)
		{
			this.AddValue(name, value, typeof(int));
		}

		// Token: 0x06004AD8 RID: 19160 RVA: 0x0010BE06 File Offset: 0x0010A006
		[CLSCompliant(false)]
		public void AddValue(string name, uint value)
		{
			this.AddValue(name, value, typeof(uint));
		}

		// Token: 0x06004AD9 RID: 19161 RVA: 0x0010BE1F File Offset: 0x0010A01F
		public void AddValue(string name, long value)
		{
			this.AddValue(name, value, typeof(long));
		}

		// Token: 0x06004ADA RID: 19162 RVA: 0x0010BE38 File Offset: 0x0010A038
		[CLSCompliant(false)]
		public void AddValue(string name, ulong value)
		{
			this.AddValue(name, value, typeof(ulong));
		}

		// Token: 0x06004ADB RID: 19163 RVA: 0x0010BE51 File Offset: 0x0010A051
		public void AddValue(string name, float value)
		{
			this.AddValue(name, value, typeof(float));
		}

		// Token: 0x06004ADC RID: 19164 RVA: 0x0010BE6A File Offset: 0x0010A06A
		public void AddValue(string name, double value)
		{
			this.AddValue(name, value, typeof(double));
		}

		// Token: 0x06004ADD RID: 19165 RVA: 0x0010BE83 File Offset: 0x0010A083
		public void AddValue(string name, decimal value)
		{
			this.AddValue(name, value, typeof(decimal));
		}

		// Token: 0x06004ADE RID: 19166 RVA: 0x0010BE9C File Offset: 0x0010A09C
		public void AddValue(string name, DateTime value)
		{
			this.AddValue(name, value, typeof(DateTime));
		}

		// Token: 0x06004ADF RID: 19167 RVA: 0x0010BEB8 File Offset: 0x0010A0B8
		internal void AddValueInternal(string name, object value, Type type)
		{
			if (this.m_nameToIndex.ContainsKey(name))
			{
				throw new SerializationException(Environment.GetResourceString("Cannot add the same member twice to a SerializationInfo object."));
			}
			this.m_nameToIndex.Add(name, this.m_currMember);
			if (this.m_currMember >= this.m_members.Length)
			{
				this.ExpandArrays();
			}
			this.m_members[this.m_currMember] = name;
			this.m_data[this.m_currMember] = value;
			this.m_types[this.m_currMember] = type;
			this.m_currMember++;
		}

		// Token: 0x06004AE0 RID: 19168 RVA: 0x0010BF44 File Offset: 0x0010A144
		internal void UpdateValue(string name, object value, Type type)
		{
			int num = this.FindElement(name);
			if (num < 0)
			{
				this.AddValueInternal(name, value, type);
				return;
			}
			this.m_data[num] = value;
			this.m_types[num] = type;
		}

		// Token: 0x06004AE1 RID: 19169 RVA: 0x0010BF7C File Offset: 0x0010A17C
		private int FindElement(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			int num;
			if (this.m_nameToIndex.TryGetValue(name, out num))
			{
				return num;
			}
			return -1;
		}

		// Token: 0x06004AE2 RID: 19170 RVA: 0x0010BFAC File Offset: 0x0010A1AC
		private object GetElement(string name, out Type foundType)
		{
			int num = this.FindElement(name);
			if (num == -1)
			{
				throw new SerializationException(Environment.GetResourceString("Member '{0}' was not found.", new object[] { name }));
			}
			foundType = this.m_types[num];
			return this.m_data[num];
		}

		// Token: 0x06004AE3 RID: 19171 RVA: 0x0010BFF4 File Offset: 0x0010A1F4
		[ComVisible(true)]
		private object GetElementNoThrow(string name, out Type foundType)
		{
			int num = this.FindElement(name);
			if (num == -1)
			{
				foundType = null;
				return null;
			}
			foundType = this.m_types[num];
			return this.m_data[num];
		}

		// Token: 0x06004AE4 RID: 19172 RVA: 0x0010C024 File Offset: 0x0010A224
		[SecuritySafeCritical]
		public object GetValue(string name, Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			RuntimeType runtimeType = type as RuntimeType;
			if (runtimeType == null)
			{
				throw new ArgumentException(Environment.GetResourceString("Type must be a runtime Type object."));
			}
			Type type2;
			object element = this.GetElement(name, out type2);
			if (RemotingServices.IsTransparentProxy(element))
			{
				if (RemotingServices.ProxyCheckCast(RemotingServices.GetRealProxy(element), runtimeType))
				{
					return element;
				}
			}
			else if (type2 == type || type.IsAssignableFrom(type2) || element == null)
			{
				return element;
			}
			return this.m_converter.Convert(element, type);
		}

		// Token: 0x06004AE5 RID: 19173 RVA: 0x0010C0A0 File Offset: 0x0010A2A0
		[ComVisible(true)]
		[SecuritySafeCritical]
		internal object GetValueNoThrow(string name, Type type)
		{
			Type type2;
			object elementNoThrow = this.GetElementNoThrow(name, out type2);
			if (elementNoThrow == null)
			{
				return null;
			}
			if (RemotingServices.IsTransparentProxy(elementNoThrow))
			{
				if (RemotingServices.ProxyCheckCast(RemotingServices.GetRealProxy(elementNoThrow), (RuntimeType)type))
				{
					return elementNoThrow;
				}
			}
			else if (type2 == type || type.IsAssignableFrom(type2) || elementNoThrow == null)
			{
				return elementNoThrow;
			}
			return this.m_converter.Convert(elementNoThrow, type);
		}

		// Token: 0x06004AE6 RID: 19174 RVA: 0x0010C0F8 File Offset: 0x0010A2F8
		public bool GetBoolean(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(bool))
			{
				return (bool)element;
			}
			return this.m_converter.ToBoolean(element);
		}

		// Token: 0x06004AE7 RID: 19175 RVA: 0x0010C130 File Offset: 0x0010A330
		public char GetChar(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(char))
			{
				return (char)element;
			}
			return this.m_converter.ToChar(element);
		}

		// Token: 0x06004AE8 RID: 19176 RVA: 0x0010C168 File Offset: 0x0010A368
		[CLSCompliant(false)]
		public sbyte GetSByte(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(sbyte))
			{
				return (sbyte)element;
			}
			return this.m_converter.ToSByte(element);
		}

		// Token: 0x06004AE9 RID: 19177 RVA: 0x0010C1A0 File Offset: 0x0010A3A0
		public byte GetByte(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(byte))
			{
				return (byte)element;
			}
			return this.m_converter.ToByte(element);
		}

		// Token: 0x06004AEA RID: 19178 RVA: 0x0010C1D8 File Offset: 0x0010A3D8
		public short GetInt16(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(short))
			{
				return (short)element;
			}
			return this.m_converter.ToInt16(element);
		}

		// Token: 0x06004AEB RID: 19179 RVA: 0x0010C210 File Offset: 0x0010A410
		[CLSCompliant(false)]
		public ushort GetUInt16(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(ushort))
			{
				return (ushort)element;
			}
			return this.m_converter.ToUInt16(element);
		}

		// Token: 0x06004AEC RID: 19180 RVA: 0x0010C248 File Offset: 0x0010A448
		public int GetInt32(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(int))
			{
				return (int)element;
			}
			return this.m_converter.ToInt32(element);
		}

		// Token: 0x06004AED RID: 19181 RVA: 0x0010C280 File Offset: 0x0010A480
		[CLSCompliant(false)]
		public uint GetUInt32(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(uint))
			{
				return (uint)element;
			}
			return this.m_converter.ToUInt32(element);
		}

		// Token: 0x06004AEE RID: 19182 RVA: 0x0010C2B8 File Offset: 0x0010A4B8
		public long GetInt64(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(long))
			{
				return (long)element;
			}
			return this.m_converter.ToInt64(element);
		}

		// Token: 0x06004AEF RID: 19183 RVA: 0x0010C2F0 File Offset: 0x0010A4F0
		[CLSCompliant(false)]
		public ulong GetUInt64(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(ulong))
			{
				return (ulong)element;
			}
			return this.m_converter.ToUInt64(element);
		}

		// Token: 0x06004AF0 RID: 19184 RVA: 0x0010C328 File Offset: 0x0010A528
		public float GetSingle(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(float))
			{
				return (float)element;
			}
			return this.m_converter.ToSingle(element);
		}

		// Token: 0x06004AF1 RID: 19185 RVA: 0x0010C360 File Offset: 0x0010A560
		public double GetDouble(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(double))
			{
				return (double)element;
			}
			return this.m_converter.ToDouble(element);
		}

		// Token: 0x06004AF2 RID: 19186 RVA: 0x0010C398 File Offset: 0x0010A598
		public decimal GetDecimal(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(decimal))
			{
				return (decimal)element;
			}
			return this.m_converter.ToDecimal(element);
		}

		// Token: 0x06004AF3 RID: 19187 RVA: 0x0010C3D0 File Offset: 0x0010A5D0
		public DateTime GetDateTime(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(DateTime))
			{
				return (DateTime)element;
			}
			return this.m_converter.ToDateTime(element);
		}

		// Token: 0x06004AF4 RID: 19188 RVA: 0x0010C408 File Offset: 0x0010A608
		public string GetString(string name)
		{
			Type type;
			object element = this.GetElement(name, out type);
			if (type == typeof(string) || element == null)
			{
				return (string)element;
			}
			return this.m_converter.ToString(element);
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06004AF5 RID: 19189 RVA: 0x0010C442 File Offset: 0x0010A642
		internal string[] MemberNames
		{
			get
			{
				return this.m_members;
			}
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06004AF6 RID: 19190 RVA: 0x0010C44A File Offset: 0x0010A64A
		internal object[] MemberValues
		{
			get
			{
				return this.m_data;
			}
		}

		// Token: 0x0400270B RID: 9995
		private const int defaultSize = 4;

		// Token: 0x0400270C RID: 9996
		private const string s_mscorlibAssemblySimpleName = "mscorlib";

		// Token: 0x0400270D RID: 9997
		private const string s_mscorlibFileName = "mscorlib.dll";

		// Token: 0x0400270E RID: 9998
		internal string[] m_members;

		// Token: 0x0400270F RID: 9999
		internal object[] m_data;

		// Token: 0x04002710 RID: 10000
		internal Type[] m_types;

		// Token: 0x04002711 RID: 10001
		private Dictionary<string, int> m_nameToIndex;

		// Token: 0x04002712 RID: 10002
		internal int m_currMember;

		// Token: 0x04002713 RID: 10003
		internal IFormatterConverter m_converter;

		// Token: 0x04002714 RID: 10004
		private string m_fullTypeName;

		// Token: 0x04002715 RID: 10005
		private string m_assemName;

		// Token: 0x04002716 RID: 10006
		private Type objectType;

		// Token: 0x04002717 RID: 10007
		private bool isFullTypeNameSetExplicit;

		// Token: 0x04002718 RID: 10008
		private bool isAssemblyNameSetExplicit;

		// Token: 0x04002719 RID: 10009
		private bool requireSameTokenInPartialTrust;
	}
}
