using NBTExplorer.Model.Search;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace NBTExplorer.Windows.Search
{
    public partial class ValueRuleForm : Form
    {
        public ValueRuleForm (Dictionary<NumericOperator, string[]> operators)
        {
            InitializeComponent();

            foreach (var op in operators)
                _selectOperator.Items.Add(op.Value[1]);

            _selectOperator.SelectedIndex = 0;
        }

        public string RuleGroupName
        {
            get { return _ruleGroup.Text; }
            set { _ruleGroup.Text = value; }
        }

        public string TagName
        {
            get { return _textName.Text; }
            set { _textName.Text = value; }
        }

        public string TagValue
        {
            get { return _textValue.Text; }
            set { _textValue.Text = value; }
        }

        public long TagValueAsLong
        {
            get
            {
                if (long.TryParse(TagValue, out long lvalue))
                    return lvalue;

                if (double.TryParse(TagValue, out double fvalue))
                    return (long)fvalue;

                return 0;
            }
        }

        public double TagValueAsDouble
        {
            get
            {
                if (double.TryParse(TagValue, out double fvalue))
                    return fvalue;

                return 0;
            }
        }

        public NumericOperator Operator
        {
            get { return (NumericOperator)_selectOperator.SelectedIndex; }
            set { _selectOperator.SelectedIndex = (int)value; }
        }

        private void _buttonOK_Click (object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TagName) || !TryParseValue()) {
                MessageBox.Show(this, Properties.Resources.ValueRuleFormErrorEmpty);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private bool TryParseValue ()
        {
            if (Operator == NumericOperator.Any)
                return true;

            if (long.TryParse(TagValue, out long lvalue) || double.TryParse(TagValue, out double fvalue))
                return true;

            return false;
        }
    }
}
