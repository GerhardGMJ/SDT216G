using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace User_Interface_Design
{
   //main class
   public partial class Form1 : Form
   {
      public Form1()
      {
         InitializeComponent();
      }
      //Code box
      private void txtCode_TextChanged( object sender, EventArgs e )
      {
         if (string.IsNullOrWhiteSpace(txtCode.Text))
          {
              MessageBox.Show("Please enter code.");
          }
      }
      //Make box
      private void txtMake_TextChanged( object sender, EventArgs e )
      {
          if (string.IsNullOrWhiteSpace(txtMake.Text))
          {
              MessageBox.Show("Please enter make.");
          }
      }
      //Quantity box
      private void txtQuantity_TextChanged( object sender, EventArgs e )
      {
          if (string.IsNullOrWhiteSpace(txtQuantity.Text))
          {
              MessageBox.Show("Please enter quantity.");
          }
      }

      private void btnAdd_Click( object sender, EventArgs e )
      {
         string code = txtCode.Text.Trim();


         // Prevent empty input
         if (string.IsNullOrWhiteSpace(code))
         {
            MessageBox.Show("Please enter.");
            return;
         }



         txtCode.Items.Add(code);

      }

      private void textBox1_TextChanged( object sender, EventArgs e )
      {
        
      }
      private void Form1_Load(object sender, EventArgs e)
      {
         // Preload
         

      }

      private void listBox1_SelectedIndexChanged( object sender, EventArgs e )
      {
                  if (txtCode.SelectedItem != null)
         {
            txtCode.Text = IblOutput.SelectedItem.ToString();
         }
      }

      private void btnDelete_Click( object sender, EventArgs e )
      {
                  if (txtCode.SelectedItem == null)
         {
            MessageBox.Show("Please select a code to remove.");
            return;
         }

         string removedCode = IblOutput.SelectedItem.ToString();

         // Remove from list
         IblOutput.Items.Remove(IblOutput.SelectedItem);

         // Display removal message
         label2.Text = $"Removed '{removedCode}'";
      }
   }
}
