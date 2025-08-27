using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorApplication
{
    public partial class frmCalculator : Form
    {
        private CalculatorClass cal;
        public frmCalculator()
        {
            cal = new CalculatorClass();
        }
        
    }
}