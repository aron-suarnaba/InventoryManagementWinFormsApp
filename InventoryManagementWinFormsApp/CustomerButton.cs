using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagementWinFormsApp
{
    public partial class CustomerButton : PictureBox
    {
        public CustomerButton()
        {
            this.SizeMode = PictureBoxSizeMode.Zoom;
        }

        public Image ImageNormal { get; set; }
        public Image ImageHover { get; set; }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e); // Notify other subscribers
            if (ImageHover != null)
            {
                this.Image = ImageHover;
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e); 
            if (ImageNormal != null)
            {
                this.Image = ImageNormal;
            }
        }
        
    }
}