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

namespace WindowsFormsApp9.Forms
{
    public partial class PlayerCharacteristic : Form
    {
        private Form1 mainForm;
        public PlayerCharacteristic(Form1 mainForm, Player player)
        {
            InitializeComponent();
            //this.FormClosing += new FormClosingEventHandler(PlayerCharacteristic_FormClosing);

            this.mainForm = mainForm;
        }

        private void PlayerCharacteristic_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show(
                "You have unsaved changes. Do you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    Application.Exit();
                }
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.mainForm.Visible = true;
            this.Close();
        }
    }
}
