
namespace GeoWindow
{
    partial class FrmGeocodificacio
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
            this.lblAdr = new System.Windows.Forms.Label();
            this.lblLat = new System.Windows.Forms.Label();
            this.lblLon = new System.Windows.Forms.Label();
            this.txtAdr = new System.Windows.Forms.TextBox();
            this.txtLat = new System.Windows.Forms.TextBox();
            this.txtLon = new System.Windows.Forms.TextBox();
            this.btnPunt = new System.Windows.Forms.Button();
            this.btnAccept = new System.Windows.Forms.Button();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitol = new System.Windows.Forms.Label();
            this.lblX = new System.Windows.Forms.Label();
            this.gMap = new GMap.NET.WindowsForms.GMapControl();
            this.btnArrow = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblAdr
            // 
            this.lblAdr.AutoSize = true;
            this.lblAdr.BackColor = System.Drawing.Color.Transparent;
            this.lblAdr.Font = new System.Drawing.Font("Agency FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdr.ForeColor = System.Drawing.Color.White;
            this.lblAdr.Location = new System.Drawing.Point(54, 110);
            this.lblAdr.Name = "lblAdr";
            this.lblAdr.Size = new System.Drawing.Size(74, 31);
            this.lblAdr.TabIndex = 0;
            this.lblAdr.Text = "Adreça:";
            // 
            // lblLat
            // 
            this.lblLat.AutoSize = true;
            this.lblLat.BackColor = System.Drawing.Color.Transparent;
            this.lblLat.Font = new System.Drawing.Font("Agency FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLat.ForeColor = System.Drawing.Color.White;
            this.lblLat.Location = new System.Drawing.Point(61, 154);
            this.lblLat.Name = "lblLat";
            this.lblLat.Size = new System.Drawing.Size(67, 31);
            this.lblLat.TabIndex = 1;
            this.lblLat.Text = "Latitud:";
            // 
            // lblLon
            // 
            this.lblLon.AutoSize = true;
            this.lblLon.BackColor = System.Drawing.Color.Transparent;
            this.lblLon.Font = new System.Drawing.Font("Agency FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLon.ForeColor = System.Drawing.Color.White;
            this.lblLon.Location = new System.Drawing.Point(288, 154);
            this.lblLon.Name = "lblLon";
            this.lblLon.Size = new System.Drawing.Size(80, 31);
            this.lblLon.TabIndex = 2;
            this.lblLon.Text = "Longitud:";
            // 
            // txtAdr
            // 
            this.txtAdr.BackColor = System.Drawing.SystemColors.HotTrack;
            this.txtAdr.Font = new System.Drawing.Font("Agency FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdr.ForeColor = System.Drawing.Color.White;
            this.txtAdr.Location = new System.Drawing.Point(134, 110);
            this.txtAdr.Name = "txtAdr";
            this.txtAdr.Size = new System.Drawing.Size(380, 35);
            this.txtAdr.TabIndex = 1;
            // 
            // txtLat
            // 
            this.txtLat.BackColor = System.Drawing.SystemColors.HotTrack;
            this.txtLat.Font = new System.Drawing.Font("Agency FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLat.ForeColor = System.Drawing.Color.White;
            this.txtLat.Location = new System.Drawing.Point(134, 154);
            this.txtLat.Name = "txtLat";
            this.txtLat.Size = new System.Drawing.Size(140, 35);
            this.txtLat.TabIndex = 2;
            // 
            // txtLon
            // 
            this.txtLon.BackColor = System.Drawing.SystemColors.HotTrack;
            this.txtLon.Font = new System.Drawing.Font("Agency FB", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLon.ForeColor = System.Drawing.Color.White;
            this.txtLon.Location = new System.Drawing.Point(374, 154);
            this.txtLon.Name = "txtLon";
            this.txtLon.Size = new System.Drawing.Size(140, 35);
            this.txtLon.TabIndex = 3;
            // 
            // btnPunt
            // 
            this.btnPunt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPunt.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPunt.ForeColor = System.Drawing.Color.Black;
            this.btnPunt.Location = new System.Drawing.Point(264, 206);
            this.btnPunt.Name = "btnPunt";
            this.btnPunt.Size = new System.Drawing.Size(250, 83);
            this.btnPunt.TabIndex = 6;
            this.btnPunt.UseVisualStyleBackColor = true;
            this.btnPunt.Click += new System.EventHandler(this.btnPunt_Click);
            // 
            // btnAccept
            // 
            this.btnAccept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccept.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAccept.Location = new System.Drawing.Point(60, 481);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(200, 70);
            this.btnAccept.TabIndex = 7;
            this.btnAccept.UseVisualStyleBackColor = true;
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.Black;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 580);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1500, 20);
            this.pnlBottom.TabIndex = 9;
            // 
            // pnlRight
            // 
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(1480, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(20, 580);
            this.pnlRight.TabIndex = 10;
            // 
            // pnlLeft
            // 
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(20, 580);
            this.pnlLeft.TabIndex = 11;
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblTitol);
            this.pnlTop.Controls.Add(this.lblX);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(20, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1460, 45);
            this.pnlTop.TabIndex = 12;
            // 
            // lblTitol
            // 
            this.lblTitol.AutoSize = true;
            this.lblTitol.BackColor = System.Drawing.Color.Transparent;
            this.lblTitol.Font = new System.Drawing.Font("Agency FB", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitol.ForeColor = System.Drawing.Color.Black;
            this.lblTitol.Location = new System.Drawing.Point(40, 5);
            this.lblTitol.Name = "lblTitol";
            this.lblTitol.Size = new System.Drawing.Size(285, 39);
            this.lblTitol.TabIndex = 0;
            this.lblTitol.Text = "Servei de Geocodificació";
            // 
            // lblX
            // 
            this.lblX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblX.AutoSize = true;
            this.lblX.Font = new System.Drawing.Font("Marlett", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.lblX.Location = new System.Drawing.Point(1404, 4);
            this.lblX.Name = "lblX";
            this.lblX.Size = new System.Drawing.Size(49, 33);
            this.lblX.TabIndex = 1;
            this.lblX.Text = "r";
            this.lblX.Click += new System.EventHandler(this.lblX_Click);
            // 
            // gMap
            // 
            this.gMap.Bearing = 0F;
            this.gMap.CanDragMap = true;
            this.gMap.EmptyTileColor = System.Drawing.Color.Navy;
            this.gMap.GrayScaleMode = false;
            this.gMap.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.gMap.LevelsKeepInMemory = 5;
            this.gMap.Location = new System.Drawing.Point(520, 56);
            this.gMap.MarkersEnabled = true;
            this.gMap.MaxZoom = 2;
            this.gMap.MinZoom = 2;
            this.gMap.MouseWheelZoomEnabled = true;
            this.gMap.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.gMap.Name = "gMap";
            this.gMap.NegativeMode = false;
            this.gMap.PolygonsEnabled = true;
            this.gMap.RetryLoadTile = 0;
            this.gMap.RoutesEnabled = true;
            this.gMap.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.gMap.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.gMap.ShowTileGridLines = false;
            this.gMap.Size = new System.Drawing.Size(925, 500);
            this.gMap.TabIndex = 13;
            this.gMap.Zoom = 0D;
            this.gMap.MouseClick += new System.Windows.Forms.MouseEventHandler(this.gMap_MouseClick);
            // 
            // btnArrow
            // 
            this.btnArrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnArrow.Location = new System.Drawing.Point(434, 481);
            this.btnArrow.Name = "btnArrow";
            this.btnArrow.Size = new System.Drawing.Size(80, 70);
            this.btnArrow.TabIndex = 16;
            this.btnArrow.UseVisualStyleBackColor = true;
            this.btnArrow.Click += new System.EventHandler(this.btnMouse_Click);
            // 
            // FrmGeocodificacio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1500, 600);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.lblLat);
            this.Controls.Add(this.lblAdr);
            this.Controls.Add(this.txtAdr);
            this.Controls.Add(this.txtLat);
            this.Controls.Add(this.lblLon);
            this.Controls.Add(this.txtLon);
            this.Controls.Add(this.btnPunt);
            this.Controls.Add(this.btnAccept);
            this.Controls.Add(this.btnArrow);
            this.Controls.Add(this.gMap);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlBottom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmGeocodificacio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Servei de Geocodificació";
            this.Load += new System.EventHandler(this.FrmGeocodificacio_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAdr;
        private System.Windows.Forms.Label lblLat;
        private System.Windows.Forms.Label lblLon;
        private System.Windows.Forms.TextBox txtAdr;
        private System.Windows.Forms.TextBox txtLat;
        private System.Windows.Forms.TextBox txtLon;
        private System.Windows.Forms.Button btnPunt;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitol;
        private System.Windows.Forms.Label lblX;
        private GMap.NET.WindowsForms.GMapControl gMap;
        private System.Windows.Forms.Button btnArrow;
    }
}

