using System.Runtime.InteropServices;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Renderer))]
public abstract class Enemy : MonoBehaviour, IDamageable {
    protected Rigidbody _rb;
    private int _currentHealth;
    protected EnemySO _enemySO;

    void Start() {
        _rb = GetComponent<Rigidbody>();
        Enemystart();
    }


    protected abstract void Enemystart();
    protected abstract void Die();
    public void Init(EnemySO enemySO) {
        _enemySO = enemySO;
        _currentHealth = _enemySO.Health;
        GetComponent<Renderer>().material.color = _enemySO.Color;
    }

    public void TakeDamage(int Damage)
    {
        _currentHealth -= Damage;
        if (_currentHealth <= 0)
        {
            Die();
        }
    }
}