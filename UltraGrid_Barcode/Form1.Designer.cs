namespace UltraGrid_Barcode
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            var appearance11 = new Infragistics.Win.Appearance();
            var appearance112 = new Infragistics.Win.Appearance();
            var appearance111 = new Infragistics.Win.Appearance();
            var appearance110 = new Infragistics.Win.Appearance();
            var appearance18 = new Infragistics.Win.Appearance();
            var appearance19 = new Infragistics.Win.Appearance();
            var appearance17 = new Infragistics.Win.Appearance();
            var appearance13 = new Infragistics.Win.Appearance();
            var appearance14 = new Infragistics.Win.Appearance();
            var appearance16 = new Infragistics.Win.Appearance();
            var appearance15 = new Infragistics.Win.Appearance();
            var appearance12 = new Infragistics.Win.Appearance();
            ultraGrid1 = new Infragistics.Win.UltraWinGrid.UltraGrid();
            ((System.ComponentModel.ISupportInitialize)ultraGrid1).BeginInit();
            SuspendLayout();
            // 
            // ultraGrid1
            // 
            ultraGrid1.DisplayLayout.AllowAutoScrollOnMouseActivation = true;
            appearance11.BackColor = SystemColors.Window;
            appearance11.BorderColor = SystemColors.InactiveCaption;
            ultraGrid1.DisplayLayout.Appearance = appearance11;
            ultraGrid1.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid;
            ultraGrid1.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.False;
            appearance112.BackColor = SystemColors.ActiveBorder;
            appearance112.BackColor2 = SystemColors.ControlDark;
            appearance112.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical;
            appearance112.BorderColor = SystemColors.Window;
            ultraGrid1.DisplayLayout.GroupByBox.Appearance = appearance112;
            appearance111.ForeColor = SystemColors.GrayText;
            ultraGrid1.DisplayLayout.GroupByBox.BandLabelAppearance = appearance111;
            ultraGrid1.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid;
            appearance110.BackColor = SystemColors.ControlLightLight;
            appearance110.BackColor2 = SystemColors.Control;
            appearance110.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal;
            appearance110.ForeColor = SystemColors.GrayText;
            ultraGrid1.DisplayLayout.GroupByBox.PromptAppearance = appearance110;
            ultraGrid1.DisplayLayout.MaxColScrollRegions = 1;
            ultraGrid1.DisplayLayout.MaxRowScrollRegions = 1;
            appearance18.BackColor = SystemColors.Window;
            appearance18.ForeColor = SystemColors.ControlText;
            ultraGrid1.DisplayLayout.Override.ActiveCellAppearance = appearance18;
            appearance19.BackColor = SystemColors.Highlight;
            appearance19.ForeColor = SystemColors.HighlightText;
            ultraGrid1.DisplayLayout.Override.ActiveRowAppearance = appearance19;
            ultraGrid1.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted;
            ultraGrid1.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted;
            appearance17.BackColor = SystemColors.Window;
            ultraGrid1.DisplayLayout.Override.CardAreaAppearance = appearance17;
            appearance13.BorderColor = Color.Silver;
            appearance13.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter;
            ultraGrid1.DisplayLayout.Override.CellAppearance = appearance13;
            ultraGrid1.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText;
            ultraGrid1.DisplayLayout.Override.CellPadding = 0;
            appearance14.BackColor = SystemColors.Control;
            appearance14.BackColor2 = SystemColors.ControlDark;
            appearance14.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element;
            appearance14.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal;
            appearance14.BorderColor = SystemColors.Window;
            ultraGrid1.DisplayLayout.Override.GroupByRowAppearance = appearance14;
            appearance16.TextHAlignAsString = "Left";
            ultraGrid1.DisplayLayout.Override.HeaderAppearance = appearance16;
            ultraGrid1.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti;
            ultraGrid1.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand;
            appearance15.BackColor = SystemColors.Window;
            appearance15.BorderColor = Color.Silver;
            ultraGrid1.DisplayLayout.Override.RowAppearance = appearance15;
            ultraGrid1.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.False;
            appearance12.BackColor = SystemColors.ControlLight;
            ultraGrid1.DisplayLayout.Override.TemplateAddRowAppearance = appearance12;
            ultraGrid1.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill;
            ultraGrid1.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate;
            ultraGrid1.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy;
            ultraGrid1.Font = new Font("Yu Gothic UI", 9F);
            ultraGrid1.Location = new Point(12, 15);
            ultraGrid1.Name = "ultraGrid1";
            ultraGrid1.Size = new Size(310, 567);
            ultraGrid1.TabIndex = 0;
            ultraGrid1.Text = "ultraGrid1";
            ultraGrid1.InitializeLayout += ultraGrid1_InitializeLayout;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(335, 594);
            Controls.Add(ultraGrid1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)ultraGrid1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Infragistics.Win.UltraWinGrid.UltraGrid ultraGrid1;
    }
}
