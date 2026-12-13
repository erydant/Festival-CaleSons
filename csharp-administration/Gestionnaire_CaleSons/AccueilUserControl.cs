using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Gestionnaire_CaleSons
{
    public partial class AccueilUserControl : UserControl
    {
        public AccueilUserControl()
        {
            InitializeComponent();

            // ======================== \/ Style \/ ========================

            logoPage.SizeMode = PictureBoxSizeMode.StretchImage;

            // ======================== /\ Style /\ ========================
        }
    }
}
