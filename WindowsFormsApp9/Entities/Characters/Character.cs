using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp9.Utils;

namespace WindowsFormsApp9.Entities.Characters
{
    public abstract class Character
    {
        protected string _name = "";
        protected int _level = 1;
        public ProgressBarValue HP;

        public Character(string name, int level) {
            this._name = name;
            this._level = level;
        }

        protected void createHpValue(int hp)
        {
            HP = new ProgressBarValue(hp);
        }

        public string getName() => _name;
        public int getLevel() => _level;
    }
}
