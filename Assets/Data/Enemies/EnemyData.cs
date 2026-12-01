using UnityEngine;


[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject {
    public EnemyType enemyType = EnemyType.White;
    public int hp = 1;
}
