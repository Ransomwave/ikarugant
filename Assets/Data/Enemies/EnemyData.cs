using UnityEngine;


[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject {
    public enum EnemyType {
        White,
        Black
    }

    public EnemyType enemyType = EnemyType.White;
    public float hp = 1f;
}
