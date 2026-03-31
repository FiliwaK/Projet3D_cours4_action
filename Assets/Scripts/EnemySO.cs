using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/Enemy Data")] // pour ajouter une option au menu 

public class EnemySO : ScriptableObject
{
    public int Health;
    public float Speed;
    public Color Color;
}
