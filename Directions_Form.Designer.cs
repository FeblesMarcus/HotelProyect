namespace Marcus_Febles_and_Yavier_Cruz
{
    partial class Directions_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelDirections = new System.Windows.Forms.Label();
            this.btnDirections = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.webViewMap = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)(this.webViewMap)).BeginInit();
            this.SuspendLayout();
            // 
            // labelDirections
            // 
            this.labelDirections.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDirections.Location = new System.Drawing.Point(227, 227);
            this.labelDirections.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDirections.Name = "labelDirections";
            this.labelDirections.Size = new System.Drawing.Size(331, 83);
            this.labelDirections.TabIndex = 3;
            this.labelDirections.Text = "Travelling on the I-89, take Exit 125 South. The hotel is on the left. Travelling" +
    " on Highway 101 North, the hotel is on the right, just before the I-89 intersect" +
    "ion.";
            this.labelDirections.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.labelDirections.Visible = false;
            // 
            // btnDirections
            // 
            this.btnDirections.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDirections.Location = new System.Drawing.Point(231, 328);
            this.btnDirections.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDirections.Name = "btnDirections";
            this.btnDirections.Size = new System.Drawing.Size(143, 92);
            this.btnDirections.TabIndex = 0;
            this.btnDirections.Text = "&Directions";
            this.btnDirections.UseVisualStyleBackColor = true;
            this.btnDirections.Click += new System.EventHandler(this.btnDirections_Click);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(416, 328);
            this.btnExit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(143, 92);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "&Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // webViewMap
            // 
            this.webViewMap.AllowExternalDrop = true;
            this.webViewMap.CreationProperties = null;
            this.webViewMap.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webViewMap.Location = new System.Drawing.Point(225, 8);
            this.webViewMap.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.webViewMap.Name = "webViewMap";
            this.webViewMap.Size = new System.Drawing.Size(361, 218);
            this.webViewMap.TabIndex = 1;
            this.webViewMap.ZoomFactor = 1D;
            this.webViewMap.Click += new System.EventHandler(this.webView21_Click);
            // 
            // Directions_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(793, 445);
            this.Controls.Add(this.webViewMap);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnDirections);
            this.Controls.Add(this.labelDirections);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Directions_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Directions";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Directions_Form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.webViewMap)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label labelDirections;
        private System.Windows.Forms.Button btnDirections;
        private System.Windows.Forms.Button btnExit;
        private Microsoft.Web.WebView2.WinForms.WebView2 webViewMap;
    }
}