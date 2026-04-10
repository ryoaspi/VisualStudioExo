using System;

public class Item
{
	public string m_name;
	public int m_heal;
	public Item(string name, int heal)
	{
		m_name = name;
		m_heal = heal;
	}


}


public class Trap
{
	public string m_name;
	public int m_damage;

	public Trap(string name, int damage)
    {
        m_name = name;
        m_damage = damage;
    }
}
