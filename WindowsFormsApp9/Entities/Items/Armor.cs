using System;

namespace WindowsFormsApp9.Entities.Items
{
    public class Armor : Item
    {
        public Armor(string name, int price, int value) : base(name, price, value) 
        {
        }

        public int getDefence() => this._value;
    }
}
