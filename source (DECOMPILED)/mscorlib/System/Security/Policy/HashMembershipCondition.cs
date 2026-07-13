using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using Mono.Security.Cryptography;

namespace System.Security.Policy
{
	// Token: 0x0200056A RID: 1386
	[ComVisible(true)]
	[Serializable]
	public sealed class HashMembershipCondition : IMembershipCondition, ISecurityEncodable, ISecurityPolicyEncodable, IDeserializationCallback, ISerializable
	{
		// Token: 0x06003E46 RID: 15942 RVA: 0x000DF417 File Offset: 0x000DD617
		internal HashMembershipCondition()
		{
		}

		// Token: 0x06003E47 RID: 15943 RVA: 0x000DF428 File Offset: 0x000DD628
		public HashMembershipCondition(HashAlgorithm hashAlg, byte[] value)
		{
			if (hashAlg == null)
			{
				throw new ArgumentNullException("hashAlg");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.hash_algorithm = hashAlg;
			this.hash_value = (byte[])value.Clone();
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06003E48 RID: 15944 RVA: 0x000DF476 File Offset: 0x000DD676
		// (set) Token: 0x06003E49 RID: 15945 RVA: 0x000DF491 File Offset: 0x000DD691
		public HashAlgorithm HashAlgorithm
		{
			get
			{
				if (this.hash_algorithm == null)
				{
					this.hash_algorithm = new SHA1Managed();
				}
				return this.hash_algorithm;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("HashAlgorithm");
				}
				this.hash_algorithm = value;
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06003E4A RID: 15946 RVA: 0x000DF4A8 File Offset: 0x000DD6A8
		// (set) Token: 0x06003E4B RID: 15947 RVA: 0x000DF4D2 File Offset: 0x000DD6D2
		public byte[] HashValue
		{
			get
			{
				if (this.hash_value == null)
				{
					throw new ArgumentException(Locale.GetText("No HashValue available."));
				}
				return (byte[])this.hash_value.Clone();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("HashValue");
				}
				this.hash_value = (byte[])value.Clone();
			}
		}

		// Token: 0x06003E4C RID: 15948 RVA: 0x000DF4F4 File Offset: 0x000DD6F4
		public bool Check(Evidence evidence)
		{
			if (evidence == null)
			{
				return false;
			}
			IEnumerator hostEnumerator = evidence.GetHostEnumerator();
			while (hostEnumerator.MoveNext())
			{
				object obj = hostEnumerator.Current;
				Hash hash = obj as Hash;
				if (hash != null)
				{
					if (this.Compare(this.hash_value, hash.GenerateHash(this.hash_algorithm)))
					{
						return true;
					}
					break;
				}
			}
			return false;
		}

		// Token: 0x06003E4D RID: 15949 RVA: 0x000DF543 File Offset: 0x000DD743
		public IMembershipCondition Copy()
		{
			return new HashMembershipCondition(this.hash_algorithm, this.hash_value);
		}

		// Token: 0x06003E4E RID: 15950 RVA: 0x000DF558 File Offset: 0x000DD758
		public override bool Equals(object o)
		{
			HashMembershipCondition hashMembershipCondition = o as HashMembershipCondition;
			return hashMembershipCondition != null && hashMembershipCondition.HashAlgorithm == this.hash_algorithm && this.Compare(this.hash_value, hashMembershipCondition.hash_value);
		}

		// Token: 0x06003E4F RID: 15951 RVA: 0x000DF593 File Offset: 0x000DD793
		public SecurityElement ToXml()
		{
			return this.ToXml(null);
		}

		// Token: 0x06003E50 RID: 15952 RVA: 0x000DF59C File Offset: 0x000DD79C
		public SecurityElement ToXml(PolicyLevel level)
		{
			SecurityElement securityElement = MembershipConditionHelper.Element(typeof(HashMembershipCondition), this.version);
			securityElement.AddAttribute("HashValue", CryptoConvert.ToHex(this.HashValue));
			securityElement.AddAttribute("HashAlgorithm", this.hash_algorithm.GetType().FullName);
			return securityElement;
		}

		// Token: 0x06003E51 RID: 15953 RVA: 0x000DF5EF File Offset: 0x000DD7EF
		public void FromXml(SecurityElement e)
		{
			this.FromXml(e, null);
		}

		// Token: 0x06003E52 RID: 15954 RVA: 0x000DF5FC File Offset: 0x000DD7FC
		public void FromXml(SecurityElement e, PolicyLevel level)
		{
			MembershipConditionHelper.CheckSecurityElement(e, "e", this.version, this.version);
			this.hash_value = CryptoConvert.FromHex(e.Attribute("HashValue"));
			string text = e.Attribute("HashAlgorithm");
			this.hash_algorithm = ((text == null) ? null : HashAlgorithm.Create(text));
		}

		// Token: 0x06003E53 RID: 15955 RVA: 0x000DF658 File Offset: 0x000DD858
		public override int GetHashCode()
		{
			int num = this.hash_algorithm.GetType().GetHashCode();
			if (this.hash_value != null)
			{
				foreach (byte b in this.hash_value)
				{
					num ^= (int)b;
				}
			}
			return num;
		}

		// Token: 0x06003E54 RID: 15956 RVA: 0x000DF69C File Offset: 0x000DD89C
		public override string ToString()
		{
			Type type = this.HashAlgorithm.GetType();
			return string.Format("Hash - {0} {1} = {2}", type.FullName, type.Assembly, CryptoConvert.ToHex(this.HashValue));
		}

		// Token: 0x06003E55 RID: 15957 RVA: 0x000DF6D8 File Offset: 0x000DD8D8
		private bool Compare(byte[] expected, byte[] actual)
		{
			if (expected.Length != actual.Length)
			{
				return false;
			}
			int num = expected.Length;
			for (int i = 0; i < num; i++)
			{
				if (expected[i] != actual[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003E56 RID: 15958 RVA: 0x00002194 File Offset: 0x00000394
		[MonoTODO("fx 2.0")]
		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		// Token: 0x06003E57 RID: 15959 RVA: 0x00002194 File Offset: 0x00000394
		[MonoTODO("fx 2.0")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04001FE1 RID: 8161
		private readonly int version = 1;

		// Token: 0x04001FE2 RID: 8162
		private HashAlgorithm hash_algorithm;

		// Token: 0x04001FE3 RID: 8163
		private byte[] hash_value;
	}
}
