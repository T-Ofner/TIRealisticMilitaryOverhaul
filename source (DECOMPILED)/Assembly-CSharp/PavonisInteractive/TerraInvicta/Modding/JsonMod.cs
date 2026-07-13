using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace PavonisInteractive.TerraInvicta.Modding
{
	// Token: 0x02000951 RID: 2385
	public class JsonMod : Mod
	{
		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06005AAF RID: 23215 RVA: 0x002B31D1 File Offset: 0x002B13D1
		// (set) Token: 0x06005AB0 RID: 23216 RVA: 0x002B31D9 File Offset: 0x002B13D9
		public string ModFileName { get; set; }

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06005AB1 RID: 23217 RVA: 0x002B31E2 File Offset: 0x002B13E2
		// (set) Token: 0x06005AB2 RID: 23218 RVA: 0x002B31EA File Offset: 0x002B13EA
		public string ModFilePath { get; set; }

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06005AB3 RID: 23219 RVA: 0x002B31F3 File Offset: 0x002B13F3
		// (set) Token: 0x06005AB4 RID: 23220 RVA: 0x002B31FB File Offset: 0x002B13FB
		public string TargetFilePath { get; set; }

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06005AB5 RID: 23221 RVA: 0x002B3204 File Offset: 0x002B1404
		// (set) Token: 0x06005AB6 RID: 23222 RVA: 0x002B320C File Offset: 0x002B140C
		public int LoadOrder { get; set; }

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06005AB7 RID: 23223 RVA: 0x002B3215 File Offset: 0x002B1415
		// (set) Token: 0x06005AB8 RID: 23224 RVA: 0x002B321D File Offset: 0x002B141D
		public List<string> TemplatesToConcatArrays { get; set; }

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06005AB9 RID: 23225 RVA: 0x002B3226 File Offset: 0x002B1426
		// (set) Token: 0x06005ABA RID: 23226 RVA: 0x002B322E File Offset: 0x002B142E
		public List<string> TemplatesToReplaceArrays { get; set; }

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06005ABB RID: 23227 RVA: 0x002B3237 File Offset: 0x002B1437
		// (set) Token: 0x06005ABC RID: 23228 RVA: 0x002B323F File Offset: 0x002B143F
		public List<string> TemplatesToReplace { get; set; }

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06005ABD RID: 23229 RVA: 0x002B3248 File Offset: 0x002B1448
		// (set) Token: 0x06005ABE RID: 23230 RVA: 0x002B3250 File Offset: 0x002B1450
		public List<JObject> FileContents { get; set; }

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06005ABF RID: 23231 RVA: 0x002B3259 File Offset: 0x002B1459
		// (set) Token: 0x06005AC0 RID: 23232 RVA: 0x002B3261 File Offset: 0x002B1461
		public bool foundVanillaMatch { get; private set; }

		// Token: 0x06005AC1 RID: 23233 RVA: 0x002B326C File Offset: 0x002B146C
		public JObject GetJObject(string dataName)
		{
			return this.FileContents.Single<JObject>((JObject x) => x.Property("dataName").Value.ToString() == dataName);
		}

		// Token: 0x06005AC2 RID: 23234 RVA: 0x002B329D File Offset: 0x002B149D
		public HashSet<string> GetDataNames()
		{
			return new HashSet<string>(this.FileContents.Select<JObject, string>((JObject s) => s["dataName"].ToString()).ToList<string>());
		}

		// Token: 0x06005AC3 RID: 23235 RVA: 0x002B32D3 File Offset: 0x002B14D3
		public void SetFoundMatch()
		{
			this.foundVanillaMatch = true;
		}
	}
}
