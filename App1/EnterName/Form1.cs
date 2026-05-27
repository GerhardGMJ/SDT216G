using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace EnterName
{
   public partial class Form1 : Form
   {
      //main form initialisation
      public Form1()
      {
         InitializeComponent();
      }
      //textbox workings area
      private void textBox1_TextChanged( object sender, EventArgs e )
      {
         // Validation to see if anything has been enterd
          if (string.IsNullOrWhiteSpace(textBox1.Text))
          {
              MessageBox.Show("Please enter your name.");
          }
          
             
      }
      //Button to activate greeting area
      private void Greeting_Click( object sender, EventArgs e )
      {
               
      
         //validation to check if the input is empty or not
         if (textBox1.Text == null)
         {
            MessageBox.Show("Please select a language to remove.");
            return;
         }else
         {
            // Message box apears when button is clicked
            MessageBox.Show($"Hello {textBox1.Text}!");
         }
      }
   }
}
