using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200001F RID: 31
	public class GameObjectCreationParameters
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00003C6A File Offset: 0x00001E6A
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00003C72 File Offset: 0x00001E72
		public string Name { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00003C7B File Offset: 0x00001E7B
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00003C83 File Offset: 0x00001E83
		public string GroupName { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00003C8C File Offset: 0x00001E8C
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00003C94 File Offset: 0x00001E94
		public Transform ParentTransform { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00003C9D File Offset: 0x00001E9D
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00003CA5 File Offset: 0x00001EA5
		public Func<InjectContext, Transform> ParentTransformGetter { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00003CAE File Offset: 0x00001EAE
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00003CB6 File Offset: 0x00001EB6
		public Vector3? Position { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00003CBF File Offset: 0x00001EBF
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00003CC7 File Offset: 0x00001EC7
		public Quaternion? Rotation { get; set; }

		// Token: 0x06000116 RID: 278 RVA: 0x00003CD0 File Offset: 0x00001ED0
		public override int GetHashCode()
		{
			return (((((17 * 29 + ((this.Name == null) ? 0 : this.Name.GetHashCode())) * 29 + ((this.GroupName == null) ? 0 : this.GroupName.GetHashCode())) * 29 + ((this.ParentTransform == null) ? 0 : this.ParentTransform.GetHashCode())) * 29 + ((this.ParentTransformGetter == null) ? 0 : this.ParentTransformGetter.GetHashCode())) * 29 + ((this.Position == null) ? 0 : this.Position.Value.GetHashCode())) * 29 + ((this.Rotation == null) ? 0 : this.Rotation.Value.GetHashCode());
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00003DB3 File Offset: 0x00001FB3
		public override bool Equals(object other)
		{
			return other is GameObjectCreationParameters && (GameObjectCreationParameters)other == this;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00003DCB File Offset: 0x00001FCB
		public bool Equals(GameObjectCreationParameters that)
		{
			return this == that;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00003DD4 File Offset: 0x00001FD4
		public static bool operator ==(GameObjectCreationParameters left, GameObjectCreationParameters right)
		{
			return object.Equals(left.Name, right.Name) && object.Equals(left.GroupName, right.GroupName);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00003DFC File Offset: 0x00001FFC
		public static bool operator !=(GameObjectCreationParameters left, GameObjectCreationParameters right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000031 RID: 49
		public static readonly GameObjectCreationParameters Default = new GameObjectCreationParameters();
	}
}
