using System;
using System.Drawing;
using System.Windows.Forms;
using Binodata.Web.Common.Models;

using ZXing;
using ZXing.QrCode;

namespace QRCodeGenerator
{
    public partial class QRCode : Form
    {
        private string sourceString = string.Empty;
        /// <summary>
        ///  Business Logic
        /// </summary>
        public QRCode()
        {
            InitializeComponent();
        }

        private string GenerateEncode()
        {
            return new BarcodeModel { Value = sourceString }.Serial();
        }

        private void GenerateQRCode(object sender, EventArgs e)
        {
            var writer = new BarcodeWriter  
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new QrCodeEncodingOptions
                {
                    Height = pictureBox1.Height,
                    Width  = pictureBox1.Width
                }
            };

            string encode = GenerateEncode();
            textBox1.Text = encode;
            Render(writer.Write(encode));
        }

        private void SourceStringChange(object sender, EventArgs e)
        {
            if( sender is TextBox )
                sourceString = (sender as TextBox).Text;
        }
    }

    /// <summary>
    ///  Access Form
    /// </summary>
    public partial class QRCode
    {
        private void Render(Bitmap bitmap)
        {
            pictureBox1.Image = bitmap;
        }
    }
}
