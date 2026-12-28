using UnityEngine;

namespace RPG
{
    /// Tells the grass where people and monsters stand, and where they have just been, so it lies down round them and gets up again behind them.
    public static class Tread
    {
        const int Most = 16, Past = 5; static readonly Vector4[] at = new Vector4[Most]; static readonly Vector4[] trail = new Vector4[Past]; static int next; static Vector3 last; static readonly int Spots = Shader.PropertyToID("_Tread"), Count = Shader.PropertyToID("_TreadCount");
        public static void Tick()
        {
            int n = 0; var me = PlayerController.I; if (!me) { Shader.SetGlobalFloat(Count, 0); return; } var p = me.transform.position;
            void Add(Vector3 q, float r) { if (n < Most && Mathf.Abs(r) > .1f) at[n++] = new Vector4(q.x, q.y, q.z, r); }
            foreach (var h in Combat.Heroes) if (h) Add(h.transform.position, 1.15f);
            // where the leader has been: it rises again over two seconds
            if ((p - last).sqrMagnitude > .8f) { trail[next] = new Vector4(last.x, last.y, last.z, 1); next = (next + 1) % Past; last = p; }
            for (int i = 0; i < Past; i++) { trail[i].w = Mathf.Max(0, trail[i].w - Time.deltaTime * .5f); Add(trail[i], -trail[i].w); }
            foreach (var f in Combat.Foes) if (f && f.Alive && (f.transform.position - p).sqrMagnitude < 400) Add(f.transform.position, Mathf.Clamp(.8f + f.Tall * .3f, 1, 2.4f));
            Shader.SetGlobalVectorArray(Spots, at); Shader.SetGlobalFloat(Count, n);
        }
    }
}
