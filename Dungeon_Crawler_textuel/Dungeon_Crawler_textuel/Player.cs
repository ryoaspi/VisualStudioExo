public class Player
{
    public string m_name;
    public int m_health;
    public int m_attack;
    public int m_level;
    public int m_currentExp;
    public int m_maxExp;

    public Player(string name)
    {
        m_name = name;
        m_health = 100;
        m_attack = 10;

        m_level = 1;
        m_currentExp = 0;
        m_maxExp = 50;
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