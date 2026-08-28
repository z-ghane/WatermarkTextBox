using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WatermarkTextBox
{
    public class WatermarkTextBox : TextBox
    {

        // ************************ variables ************************

        #region variables

        protected string _waterMarkText = "Default Watermark ...";

        protected Color _waterMarkColor;

        protected Color _waterMarkActiveColor;

        private Font _waterMarkFont;

        private RightToLeft _waterMarkRightToLeft;

        private Panel _pnl_waterMarkContainer;

        private Label _lbl = new Label();


        #endregion variables


        // ************************ Properties ************************

        #region Properties

        [Category("Watermark attribtues")]
        [Description("Sets the text of the watermark")]
        [DisplayName("WaterMark Text")]
        public string WaterMarkText
        {
            get
            {
                return _waterMarkText;
            }
            set
            {
                _waterMarkText = value;
                Invalidate();
            }
        }


        [Category("Watermark attribtues")]
        [Description("Sets the RightToLeft of the watermark")]
        [DisplayName("WaterMark RightToLeft")]
        public RightToLeft WaterMarkRightToLeft
        {
            get
            {
                return _waterMarkRightToLeft;
            }
            set
            {
                _waterMarkRightToLeft = value;
                Invalidate();
            }
        }


        [Description("When the control gaines focus, this color will be used as the watermark's forecolor")]
        [Category("Watermark attribtues")]
        [DisplayName("WaterMark ActiveForeColor")]
        public Color WaterMarkActiveForeColor
        {
            get
            {
                return _waterMarkActiveColor;
            }
            set
            {
                _waterMarkActiveColor = value;
                Invalidate();
            }
        }


        [Description("When the control looses focus, this color will be used as the watermark's forecolor")]
        [Category("Watermark attribtues")]
        [DisplayName("WaterMark ForeColor")]
        public Color WaterMarkForeColor
        {
            get
            {
                return _waterMarkColor;
            }
            set
            {
                _waterMarkColor = value;
                Invalidate();
            }
        }


        [Category("Watermark attribtues")]
        [Description("The font used on the watermark. " +
            "Default is the same as the control")]
        [DisplayName("WaterMark Font")]
        public Font WaterMarkFont
        {
            get
            {
                return _waterMarkFont;
            }
            set
            {
                _waterMarkFont = value;
                Invalidate();
            }
        }

        #endregion Properties


        // ************************ constructor ************************

        #region constructor

        public WatermarkTextBox()
        {
            Initialize();
        }


        private void Initialize()
        {
            // --- 

            _waterMarkColor = Color.LightGray;
            _waterMarkActiveColor = Color.Gray;
            _waterMarkFont = Font;
            _waterMarkRightToLeft = RightToLeft;


            // --- pnl

            _pnl_waterMarkContainer = null;

            // --- lbl

            _lbl.Margin = new Padding(0);
            _lbl.Padding = new Padding(0);
            _lbl.Dock = DockStyle.Fill;
            _lbl.TextAlign = ContentAlignment.MiddleLeft;


            // --- DrawWaterMark

            DrawWaterMark();


            // --- 

            _lbl.Click += waterMarkContainer_Click;
            base.Enter += ThisHasFocus;
            base.Leave += ThisWasLeaved;
            base.TextChanged += ThisTextChanged;
        }


        #endregion constructor


        // ************************ DrawWaterMark panel ************************

        #region DrawWaterMark panel

        private void DrawWaterMark()
        {
            if (_pnl_waterMarkContainer == null && TextLength <= 0)
            {
                // ----- panel

                _pnl_waterMarkContainer = new Panel();
                // events :
                _pnl_waterMarkContainer.Paint += waterMarkContainer_Paint;
                _pnl_waterMarkContainer.Invalidate();
                _pnl_waterMarkContainer.Click += waterMarkContainer_Click;


                // ----- this

                base.Controls.Add(_pnl_waterMarkContainer);
            }
        }


        private void waterMarkContainer_Paint(object sender, PaintEventArgs e)
        {
            // --- properties

            _pnl_waterMarkContainer.Margin = new Padding(0);
            _pnl_waterMarkContainer.Padding = new Padding(0);

            // to see the blinking pointer under the panel 
            _pnl_waterMarkContainer.Location = new Point(2, -2);

            _pnl_waterMarkContainer.Height = base.Height;

            _pnl_waterMarkContainer.Width = base.Width - 8;

            _pnl_waterMarkContainer.Anchor =
                AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;


            // --- label
            _pnl_waterMarkContainer.Controls.Add(_lbl);
            setLabel();
        }


        private void setLabel()
        {
            _lbl.Text = _waterMarkText;
            _lbl.RightToLeft = _waterMarkRightToLeft;
            _lbl.Font = _waterMarkFont;

            _lbl.ForeColor =
                base.ContainsFocus ?
                _waterMarkActiveColor :
                _waterMarkColor;
        }


        private void waterMarkContainer_Click(object sender, EventArgs e)
        {
            Focus();
        }

        #endregion DrawWaterMark panel


        // ************************ this events ************************

        #region this events

        private void ThisHasFocus(object sender, EventArgs e)
        {
            if (TextLength <= 0)
            {
                RemoveWaterMark();
                DrawWaterMark();
            }
        }


        private void ThisWasLeaved(object sender, EventArgs e)
        {
            if (TextLength > 0)
            {
                RemoveWaterMark();
            }
            else
            {
                Invalidate();
            }
        }


        private void ThisTextChanged(object sender, EventArgs e)
        {
            if (TextLength > 0)
            {
                RemoveWaterMark();
            }
            else
            {
                DrawWaterMark();
            }
        }


        private void RemoveWaterMark()
        {
            if (_pnl_waterMarkContainer != null)
            {
                base.Controls.Remove(_pnl_waterMarkContainer);
                _pnl_waterMarkContainer = null;
            }
        }

        #endregion this events


        // ************************  ************************

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            DrawWaterMark();
        }


        protected override void OnInvalidated(InvalidateEventArgs e)
        {
            base.OnInvalidated(e);
            if (_pnl_waterMarkContainer != null)
            {
                _pnl_waterMarkContainer.Invalidate();
            }
        }



    }
}
