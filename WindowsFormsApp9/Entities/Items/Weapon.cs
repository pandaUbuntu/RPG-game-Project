using System;

namespace WindowsFormsApp9.Entities.Items
{
    public class Weapon : Item
    {
        public Weapon(string name, int price, int value) : base(name, price, value)
        {
        }

        public int getDamage() => this._value;
    }
}
