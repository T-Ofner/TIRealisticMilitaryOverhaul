using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x02000572 RID: 1394
	[ComVisible(true)]
	[Serializable]
	public sealed class NetCodeGroup : CodeGroup
	{
		// Token: 0x06003E69 RID: 15977 RVA: 0x000DF87E File Offset: 0x000DDA7E
		public NetCodeGroup(IMembershipCondition membershipCondition)
			: base(membershipCondition, null)
		{
		}

		// Token: 0x06003E6A RID: 15978 RVA: 0x000DF893 File Offset: 0x000DDA93
		internal NetCodeGroup(SecurityElement e, PolicyLevel level)
			: base(e, level)
		{
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06003E6B RID: 15979 RVA: 0x0000A42E File Offset: 0x0000862E
		public override string AttributeString
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06003E6C RID: 15980 RVA: 0x000DECA8 File Offset: 0x000DCEA8
		public override string MergeLogic
		{
			get
			{
				return "Union";
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06003E6D RID: 15981 RVA: 0x000DF8A8 File Offset: 0x000DDAA8
		public override string PermissionSetName
		{
			get
			{
				return "Same site Web";
			}
		}

		// Token: 0x06003E6E RID: 15982 RVA: 0x000DF8B0 File Offset: 0x000DDAB0
		[MonoTODO("(2.0) missing validations")]
		public void AddConnectAccess(string originScheme, CodeConnectAccess connectAccess)
		{
			if (originScheme == null)
			{
				throw new ArgumentException("originScheme");
			}
			if (originScheme == NetCodeGroup.AbsentOriginScheme && connectAccess.Scheme == CodeConnectAccess.OriginScheme)
			{
				throw new ArgumentOutOfRangeException("connectAccess", Locale.GetText("Schema == CodeConnectAccess.OriginScheme"));
			}
			if (this._rules.ContainsKey(originScheme))
			{
				if (connectAccess != null)
				{
					CodeConnectAccess[] array = (CodeConnectAccess[])this._rules[originScheme];
					CodeConnectAccess[] array2 = new CodeConnectAccess[array.Length + 1];
					Array.Copy(array, 0, array2, 0, array.Length);
					array2[array.Length] = connectAccess;
					this._rules[originScheme] = array2;
					return;
				}
			}
			else
			{
				CodeConnectAccess[] array3 = new CodeConnectAccess[] { connectAccess };
				this._rules.Add(originScheme, array3);
			}
		}

		// Token: 0x06003E6F RID: 15983 RVA: 0x000DF968 File Offset: 0x000DDB68
		public override CodeGroup Copy()
		{
			NetCodeGroup netCodeGroup = new NetCodeGroup(base.MembershipCondition);
			netCodeGroup.Name = base.Name;
			netCodeGroup.Description = base.Description;
			netCodeGroup.PolicyStatement = base.PolicyStatement;
			foreach (object obj in base.Children)
			{
				CodeGroup codeGroup = (CodeGroup)obj;
				netCodeGroup.AddChild(codeGroup.Copy());
			}
			return netCodeGroup;
		}

		// Token: 0x06003E70 RID: 15984 RVA: 0x000DF9F8 File Offset: 0x000DDBF8
		private bool Equals(CodeConnectAccess[] rules1, CodeConnectAccess[] rules2)
		{
			for (int i = 0; i < rules1.Length; i++)
			{
				bool flag = false;
				for (int j = 0; j < rules2.Length; j++)
				{
					if (rules1[i].Equals(rules2[j]))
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

		// Token: 0x06003E71 RID: 15985 RVA: 0x000DFA3C File Offset: 0x000DDC3C
		public override bool Equals(object o)
		{
			if (!base.Equals(o))
			{
				return false;
			}
			NetCodeGroup netCodeGroup = o as NetCodeGroup;
			if (netCodeGroup == null)
			{
				return false;
			}
			foreach (object obj in this._rules)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				CodeConnectAccess[] array = (CodeConnectAccess[])netCodeGroup._rules[dictionaryEntry.Key];
				bool flag;
				if (array != null)
				{
					flag = this.Equals((CodeConnectAccess[])dictionaryEntry.Value, array);
				}
				else
				{
					flag = dictionaryEntry.Value == null;
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003E72 RID: 15986 RVA: 0x000DFAF8 File Offset: 0x000DDCF8
		public DictionaryEntry[] GetConnectAccessRules()
		{
			DictionaryEntry[] array = new DictionaryEntry[this._rules.Count];
			this._rules.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06003E73 RID: 15987 RVA: 0x000DFB24 File Offset: 0x000DDD24
		public override int GetHashCode()
		{
			if (this._hashcode == 0)
			{
				this._hashcode = base.GetHashCode();
				foreach (object obj in this._rules)
				{
					CodeConnectAccess[] array = (CodeConnectAccess[])((DictionaryEntry)obj).Value;
					if (array != null)
					{
						foreach (CodeConnectAccess codeConnectAccess in array)
						{
							this._hashcode ^= codeConnectAccess.GetHashCode();
						}
					}
				}
			}
			return this._hashcode;
		}

		// Token: 0x06003E74 RID: 15988 RVA: 0x000DFBD4 File Offset: 0x000DDDD4
		public override PolicyStatement Resolve(Evidence evidence)
		{
			if (evidence == null)
			{
				throw new ArgumentNullException("evidence");
			}
			if (!base.MembershipCondition.Check(evidence))
			{
				return null;
			}
			PermissionSet permissionSet = null;
			if (base.PolicyStatement == null)
			{
				permissionSet = new PermissionSet(PermissionState.None);
			}
			else
			{
				permissionSet = base.PolicyStatement.PermissionSet.Copy();
			}
			if (base.Children.Count > 0)
			{
				foreach (object obj in base.Children)
				{
					PolicyStatement policyStatement = ((CodeGroup)obj).Resolve(evidence);
					if (policyStatement != null)
					{
						permissionSet = permissionSet.Union(policyStatement.PermissionSet);
					}
				}
			}
			PolicyStatement policyStatement2 = base.PolicyStatement.Copy();
			policyStatement2.PermissionSet = permissionSet;
			return policyStatement2;
		}

		// Token: 0x06003E75 RID: 15989 RVA: 0x000DFCA0 File Offset: 0x000DDEA0
		public void ResetConnectAccess()
		{
			this._rules.Clear();
		}

		// Token: 0x06003E76 RID: 15990 RVA: 0x000DFCB0 File Offset: 0x000DDEB0
		public override CodeGroup ResolveMatchingCodeGroups(Evidence evidence)
		{
			if (evidence == null)
			{
				throw new ArgumentNullException("evidence");
			}
			CodeGroup codeGroup = null;
			if (base.MembershipCondition.Check(evidence))
			{
				codeGroup = this.Copy();
				foreach (object obj in base.Children)
				{
					CodeGroup codeGroup2 = ((CodeGroup)obj).ResolveMatchingCodeGroups(evidence);
					if (codeGroup2 != null)
					{
						codeGroup.AddChild(codeGroup2);
					}
				}
			}
			return codeGroup;
		}

		// Token: 0x06003E77 RID: 15991 RVA: 0x000DFD38 File Offset: 0x000DDF38
		[MonoTODO("(2.0) Add new stuff (CodeConnectAccess) into XML")]
		protected override void CreateXml(SecurityElement element, PolicyLevel level)
		{
			base.CreateXml(element, level);
		}

		// Token: 0x06003E78 RID: 15992 RVA: 0x000DFD42 File Offset: 0x000DDF42
		[MonoTODO("(2.0) Parse new stuff (CodeConnectAccess) from XML")]
		protected override void ParseXml(SecurityElement e, PolicyLevel level)
		{
			base.ParseXml(e, level);
		}

		// Token: 0x04001FE6 RID: 8166
		public static readonly string AbsentOriginScheme = string.Empty;

		// Token: 0x04001FE7 RID: 8167
		public static readonly string AnyOtherOriginScheme = "*";

		// Token: 0x04001FE8 RID: 8168
		private Hashtable _rules = new Hashtable();

		// Token: 0x04001FE9 RID: 8169
		private int _hashcode;
	}
}
