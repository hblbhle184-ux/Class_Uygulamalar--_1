using System.Security.Cryptography.Pkcs;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {    
       Kitap kitap = new Kitap();

        class Kitap
        {
            public string Ad;
            public string Yazar;
            public int SayfaSayisi;
        }
        public Form1()
        {
            InitializeComponent();
        }
  //kitap.Ad = textBox1.Text.ToString();
            //kitap.Yazar = textBox2.Text.ToString();

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                kitap.Ad = textBox1.Text.ToString();

                kitap.Yazar = textBox2.Text.ToString();

                kitap.SayfaSayisi = Convert.ToInt16(textBox3.Text);

                textBox1.Clear();

                textBox2.Clear();

                textBox3.Clear();
                textBox1.Focus(); //:)
                listBox1.Items.Add("Kitap Adı: " + kitap.Ad);

                listBox1.Items.Add("Kitap Yazarı: " + kitap.Yazar);

                listBox1.Items.Add("Kitap Sayfa Sayısı: " + kitap.SayfaSayisi);

                listBox1.Items.Add("========================".ToLower());

            }
            catch (Exception ex)
            { 
                MessageBox.Show("Hata Lütfen Doğru Bilgiler Giriniz! \nDetay: " + ex.Message);
            }
        }
    }
}
