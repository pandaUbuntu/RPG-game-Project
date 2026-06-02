using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp9.Entities.Characters;
using WindowsFormsApp9.Forms;

namespace WindowsFormsApp9
{
    public partial class Form1 : Form
    {
        private Player player; 
        public Form1()
        {
            InitializeComponent();
            this.player = new Player("Василько");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PlayerCharacteristic pcForm = new PlayerCharacteristic(this, player);

            pcForm.Show();

            this.Visible = false;
        }
    }
}
