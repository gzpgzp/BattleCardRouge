using UnityEngine;

namespace Core.Skill
{
    public static class SkillTool
    {
        public static int BuildCollidableLayerMask(int myLayer)
        {
            int mask = 0;
            for (int l = 0; l < 32; l++)
            {
                if (!Physics2D.GetIgnoreLayerCollision(myLayer, l))
                    mask |= 1 << l;
            }

            return mask;
        }

        /// <summary>
        /// 在矩形区域内获取“可碰撞”的 Collider2D。
        /// - center: 世界坐标中心
        /// - size: 矩形宽高（世界单位）
        /// - angleDeg: 旋转角（度）
        /// - myLayer: 作为参照物的层（用于套用层碰撞矩阵）
        /// - buffer: 结果写入的外部缓冲（你可重用同一数组避免 GC）
        /// - self: 可选；若提供，则会排除自己/同刚体，并考虑 IgnoreCollision
        /// - includeTriggers: 是否把触发器算作“可碰撞”（默认 false）
        /// 返回：写入 buffer 的数量
        /// </summary>
        public static int OverlapBoxCollidables(
            Vector2 center, Vector2 size, float angleDeg,
            int myLayer, Collider2D[] buffer,
            Collider2D self = null, bool includeTriggers = false)
        {
            int mask = BuildCollidableLayerMask(myLayer);
            int count = Physics2D.OverlapBoxNonAlloc(center, size, angleDeg, buffer, mask);

            // 逐个过滤得到“真正可碰撞”的
            int w = 0;
            for (int i = 0; i < count; i++)
            {
                var c = buffer[i];
                if (!c || !c.enabled) continue;
                if (!includeTriggers && c.isTrigger) continue;

                if (self != null)
                {
                    if (c == self) continue;
                    // 同一个刚体上的其他 Collider 视为自身，排除
                    if (self.attachedRigidbody && c.attachedRigidbody &&
                        self.attachedRigidbody == c.attachedRigidbody) continue;

                    // 被显式 IgnoreCollision 的也排除
                    if (Physics2D.GetIgnoreCollision(self, c)) continue;
                }

                buffer[w++] = c; // 压缩保留
            }

            return w;
        }

        /// <summary>只判断是否存在任意一个“可碰撞”的 Collider2D（小缓冲临时数组，不在热路径用）</summary>
        public static bool AnyCollidableInBox(
            Vector2 center, Vector2 size, float angleDeg,
            int myLayer, Collider2D self = null, bool includeTriggers = false)
        {
            // 小容量足够做“有无”判断；需要更大覆盖请传你自己的复用缓冲
            Collider2D[] tmp = new Collider2D[8];
            int n = OverlapBoxCollidables(center, size, angleDeg, myLayer, tmp, self, includeTriggers);
            return n > 0;
        }
    }
}