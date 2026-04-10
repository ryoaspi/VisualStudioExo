public class Enemy
{
    public string m_name;
    public int m_health;
    public int m_attack;
    public int m_expLoot;

    public Enemy(string name, int health, int attack, int expLoot)
    {
        m_name = name;
        m_health = health;
        m_attack = attack;
        m_expLoot = expLoot;
    }

    public void TakeDamage(int damage)
    {
        m_health -= damage;
    }

    public bool IsAlive()
    {

        return m_health > 0;
    }
}