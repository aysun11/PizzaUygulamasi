using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaUygulaması
{
    public partial class Form1 : Form
    {
        int fiyat = 0;
        string pizzaCesidi;
        string pizzaBoyut;
        string EkMalzeme;
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                fiyat += 500;
                pizzaCesidi = "Margherita";
            }
            else
            {
                fiyat -= 500;
            }
            label23.Text = fiyat.ToString() + " TL";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                fiyat += 400;
                pizzaCesidi = "Pepperoni";
            }
            else
            {
                fiyat -= 400;
            }
            label23.Text = fiyat.ToString() + " TL";
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                fiyat += 300;
                pizzaCesidi = "Sucuksever";
            }
            else
            {
                fiyat -= 300;
            }
            label23.Text = fiyat.ToString() + " TL";
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked)
            {
                fiyat += 200;
                pizzaCesidi = "Karışık";
            }
            else
            {
                fiyat -= 200;
            }
            label23.Text = fiyat.ToString() + " TL";
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton7.Checked)
            {
                fiyat += 10;
                pizzaBoyut = "Pepperoni";
            }
            else
            {
                fiyat -= 10;
            }
            label23.Text = fiyat.ToString() + " TL";
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton6.Checked)
            {
                fiyat += 20;
                pizzaBoyut = "Büyük";

            }
            else
            {
                fiyat -= 20;
            }
            label23.Text = fiyat.ToString() + " Tl";
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton5.Checked)
            {
                fiyat += 30;
                pizzaBoyut = "Ekstra Büyük";
            }
            else
            {
                fiyat -= 30;
            }
            label23.Text = fiyat.ToString() + " TL";
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                fiyat += 8;
                EkMalzeme = "Peynir";
            }
            else
            {
                fiyat -= 8;
            }
            label23.Text = fiyat.ToString() + " TL";
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                fiyat += 10;
                EkMalzeme = "sucuk";
            }
            else
            {
                fiyat -= 10;
            }
            label23.Text = fiyat.ToString() + " TL";
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                fiyat += 5;
                EkMalzeme = "sos";
            }
            else
            {
                fiyat -= 5;
            }
            label23.Text = fiyat.ToString() + " TL";
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                fiyat += 15;
                EkMalzeme = "Mantar";
            }
            else
            {
                fiyat -= 15;
            }
            label23.Text = fiyat.ToString() + " TL";
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked)
            {
                fiyat += 5;
                EkMalzeme = "Zeytin";
            }
            else
            {
                fiyat -= 5;
            }
            label23.Text = fiyat.ToString() + " TL";
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox6.Checked)
            {
                fiyat += 5;
                EkMalzeme = "Biber";
            }
            else
            {
                fiyat -= 5;
            }
            label23.Text = fiyat.ToString() + " TL";
        }

        private void radioButton8_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton8.Checked)
            {
                pizzaBoyut = "kücük";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
        
            string ad = textBox1.Text;
            string soyad=textBox2.Text;
            string telefon = textBox3.Text;
            string adresBas=textBox4.Text;
            string adres=textBox5.Text;
            if (ad!="" && soyad!="" && telefon!="" && adresBas!="" && adres != "")
            {
                MessageBox.Show("Siparişiniz Alındı. Toplam Tuta " + fiyat + " TL");
                label25.Text = "Sipariş Özeti: Kullanıcı Bilgi " + ad + " " + soyad + " " + telefon + " " + pizzaBoyut + " boy " + pizzaCesidi + " pizza";
            }
            else {
                MessageBox.Show("Lütfen Boş ALan Bırakmayınız.");
                
              
        }}
    }
}
