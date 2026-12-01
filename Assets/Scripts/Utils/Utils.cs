using UnityEngine;

public static class Utils {

    /// <summary>
    /// Helper method to check if a GameObject's layer is inside a LayerMask
    /// 
    /// <code>
    /// var mask = LayerMask.GetMask("Enemy", "Destructible");
    /// IsInLayterMask(gameObject, mask);
    /// </code>
    /// </summary>
    public static bool IsInLayerMask(GameObject obj, LayerMask mask) {

        return (mask.value & (1 << obj.layer)) != 0;
    }
}