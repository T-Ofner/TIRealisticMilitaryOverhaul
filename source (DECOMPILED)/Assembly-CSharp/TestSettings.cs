using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

// Token: 0x020003F9 RID: 1017
[CreateAssetMenu(fileName = "TestSettings", menuName = "Installers/TestSettings")]
public class TestSettings : ScriptableObjectInstaller<TestSettings>
{
	// Token: 0x060014DA RID: 5338 RVA: 0x00065C04 File Offset: 0x00063E04
	public override void InstallBindings()
	{
		base.Container.BindInstance<TestSettings.TemplateSettings>(this.templateSettings);
		base.Container.BindInstance<TestSettings.EntitySettings>(this.entitySettings);
		base.Container.BindInstance<TestSettings.DebugSettings>(this.debugSettings);
	}

	// Token: 0x04001238 RID: 4664
	public TestSettings.TemplateSettings templateSettings;

	// Token: 0x04001239 RID: 4665
	public TestSettings.EntitySettings entitySettings;

	// Token: 0x0400123A RID: 4666
	public TestSettings.DebugSettings debugSettings;

	// Token: 0x02000BED RID: 3053
	[Serializable]
	public class TemplateSettings
	{
		// Token: 0x04004C4D RID: 19533
		public List<string> templates;
	}

	// Token: 0x02000BEE RID: 3054
	[Serializable]
	public class EntitySettings
	{
		// Token: 0x04004C4E RID: 19534
		public GameObject entityPrefab;

		// Token: 0x04004C4F RID: 19535
		public GameObject gameTimePrefab;
	}

	// Token: 0x02000BEF RID: 3055
	[Serializable]
	public class DebugSettings
	{
		// Token: 0x04004C50 RID: 19536
		public bool ShowCameraDebug;
	}
}
