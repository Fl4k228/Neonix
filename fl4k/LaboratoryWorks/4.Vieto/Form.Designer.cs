using System.ComponentModel;
using System.Windows.Forms;

namespace fl4k
{
    partial class VietoForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            AutoScaleMode = AutoScaleMode.Font;
            Name = "VietoForm";
        }
    }
}
