using UnityEngine;
using System;


[Serializable]
public abstract class EffectBase: MonoBehaviour
{
    // ---------- Public Methods ----------
    public abstract bool Apply(GameObject target);
}
