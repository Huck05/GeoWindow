
namespace Ubicacions_destinacions_magatzems
{
    partial class frmGestio
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGestio));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtDescUbi = new System.Windows.Forms.TextBox();
            this.txtDirrecio = new System.Windows.Forms.TextBox();
            this.txtLongitud = new System.Windows.Forms.TextBox();
            this.txtLatitud = new System.Windows.Forms.TextBox();
            this.txtSigla = new System.Windows.Forms.TextBox();
            this.cmbTipusUbi = new System.Windows.Forms.ComboBox();
            this.cmbAlmacen = new System.Windows.Forms.ComboBox();
            this.btnAlmacen = new System.Windows.Forms.Button();
            this.btnUbi = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnNouRegistre = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.entityCommand1 = new System.Data.Entity.Core.EntityClient.EntityCommand();
            this.entityCommand2 = new System.Data.Entity.Core.EntityClient.EntityCommand();
            this.gMapControl1 = new GMap.NET.WindowsForms.GMapControl();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label1.Location = new System.Drawing.Point(12, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 17);
            this.label1.TabIndex = 8;
            this.label1.Text = "DESCRIPCIÓ UBICACIÓ: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label2.Location = new System.Drawing.Point(96, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 17);
            this.label2.TabIndex = 9;
            this.label2.Text = "DIRRECIÓ: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label3.Location = new System.Drawing.Point(104, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 17);
            this.label3.TabIndex = 10;
            this.label3.Text = "LATITUD: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label4.Location = new System.Drawing.Point(314, 99);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 17);
            this.label4.TabIndex = 11;
            this.label4.Text = "LONGITUD: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label5.Location = new System.Drawing.Point(45, 139);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(132, 17);
            this.label5.TabIndex = 12;
            this.label5.Text = "TIPUS D\'UBICACIÓ:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label6.Location = new System.Drawing.Point(18, 180);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(159, 17);
            this.label6.TabIndex = 13;
            this.label6.Text = "ALMACÉN LOGÍSTICO: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label7.Location = new System.Drawing.Point(126, 224);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(52, 17);
            this.label7.TabIndex = 14;
            this.label7.Text = "SIGLA:";
            // 
            // txtDescUbi
            // 
            this.txtDescUbi.Location = new System.Drawing.Point(184, 31);
            this.txtDescUbi.Name = "txtDescUbi";
            this.txtDescUbi.Size = new System.Drawing.Size(369, 22);
            this.txtDescUbi.TabIndex = 15;
            // 
            // txtDirrecio
            // 
            this.txtDirrecio.Location = new System.Drawing.Point(184, 60);
            this.txtDirrecio.Name = "txtDirrecio";
            this.txtDirrecio.Size = new System.Drawing.Size(369, 22);
            this.txtDirrecio.TabIndex = 16;
            // 
            // txtLongitud
            // 
            this.txtLongitud.Enabled = false;
            this.txtLongitud.Location = new System.Drawing.Point(405, 96);
            this.txtLongitud.Name = "txtLongitud";
            this.txtLongitud.Size = new System.Drawing.Size(145, 22);
            this.txtLongitud.TabIndex = 17;
            // 
            // txtLatitud
            // 
            this.txtLatitud.Enabled = false;
            this.txtLatitud.Location = new System.Drawing.Point(184, 96);
            this.txtLatitud.Name = "txtLatitud";
            this.txtLatitud.Size = new System.Drawing.Size(124, 22);
            this.txtLatitud.TabIndex = 18;
            // 
            // txtSigla
            // 
            this.txtSigla.Location = new System.Drawing.Point(184, 221);
            this.txtSigla.Name = "txtSigla";
            this.txtSigla.Size = new System.Drawing.Size(47, 22);
            this.txtSigla.TabIndex = 19;
            // 
            // cmbTipusUbi
            // 
            this.cmbTipusUbi.FormattingEnabled = true;
            this.cmbTipusUbi.Location = new System.Drawing.Point(184, 139);
            this.cmbTipusUbi.Name = "cmbTipusUbi";
            this.cmbTipusUbi.Size = new System.Drawing.Size(369, 24);
            this.cmbTipusUbi.TabIndex = 20;
            // 
            // cmbAlmacen
            // 
            this.cmbAlmacen.FormattingEnabled = true;
            this.cmbAlmacen.Location = new System.Drawing.Point(184, 180);
            this.cmbAlmacen.Name = "cmbAlmacen";
            this.cmbAlmacen.Size = new System.Drawing.Size(366, 24);
            this.cmbAlmacen.TabIndex = 21;
            // 
            // btnAlmacen
            // 
            this.btnAlmacen.BackColor = System.Drawing.Color.Purple;
            this.btnAlmacen.BackgroundImage = global::Ubicacions_destinacions_magatzems.Properties.Resources.logo_almacen;
            this.btnAlmacen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAlmacen.Location = new System.Drawing.Point(559, 180);
            this.btnAlmacen.Name = "btnAlmacen";
            this.btnAlmacen.Size = new System.Drawing.Size(75, 74);
            this.btnAlmacen.TabIndex = 23;
            this.btnAlmacen.UseVisualStyleBackColor = false;
            // 
            // btnUbi
            // 
            this.btnUbi.BackColor = System.Drawing.Color.Purple;
            this.btnUbi.BackgroundImage = global::Ubicacions_destinacions_magatzems.Properties.Resources.logo_pin__1_;
            this.btnUbi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnUbi.Location = new System.Drawing.Point(559, 70);
            this.btnUbi.Name = "btnUbi";
            this.btnUbi.Size = new System.Drawing.Size(72, 74);
            this.btnUbi.TabIndex = 22;
            this.btnUbi.UseVisualStyleBackColor = false;
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(15, 292);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(200, 56);
            this.btnActualizar.TabIndex = 24;
            this.btnActualizar.Text = "button1";
            this.btnActualizar.UseVisualStyleBackColor = true;
            // 
            // btnNouRegistre
            // 
            this.btnNouRegistre.Location = new System.Drawing.Point(237, 292);
            this.btnNouRegistre.Name = "btnNouRegistre";
            this.btnNouRegistre.Size = new System.Drawing.Size(200, 56);
            this.btnNouRegistre.TabIndex = 25;
            this.btnNouRegistre.Text = "button2";
            this.btnNouRegistre.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(13, 355);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1368, 393);
            this.dataGridView1.TabIndex = 26;
            // 
            // entityCommand1
            // 
            this.entityCommand1.CommandTimeout = 0;
            this.entityCommand1.CommandTree = null;
            this.entityCommand1.Connection = null;
            this.entityCommand1.EnablePlanCaching = true;
            this.entityCommand1.Transaction = null;
            // 
            // entityCommand2
            // 
            this.entityCommand2.CommandTimeout = 0;
            this.entityCommand2.CommandTree = null;
            this.entityCommand2.Connection = null;
            this.entityCommand2.EnablePlanCaching = true;
            this.entityCommand2.Transaction = null;
            // 
            // gMapControl1
            // 
            this.gMapControl1.Bearing = 0F;
            this.gMapControl1.CanDragMap = true;
            this.gMapControl1.EmptyTileColor = System.Drawing.Color.Navy;
            this.gMapControl1.GrayScaleMode = false;
            this.gMapControl1.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.gMapControl1.LevelsKeepInMemory = 5;
            this.gMapControl1.Location = new System.Drawing.Point(671, 31);
            this.gMapControl1.MarkersEnabled = true;
            this.gMapControl1.MaxZoom = 2;
            this.gMapControl1.MinZoom = 2;
            this.gMapControl1.MouseWheelZoomEnabled = true;
            this.gMapControl1.MouseWheelZoomType = GMap.NET.Controls.MouseWheelZoomType.MousePositionAndCenter;
            this.gMapControl1.Name = "gMapControl1";
            this.gMapControl1.NegativeMode = false;
            this.gMapControl1.PolygonsEnabled = true;
            this.gMapControl1.RetryLoadTile = 0;
            this.gMapControl1.RoutesEnabled = true;
            this.gMapControl1.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.gMapControl1.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.gMapControl1.ShowTileGridLines = false;
            this.gMapControl1.Size = new System.Drawing.Size(710, 296);
            this.gMapControl1.TabIndex = 27;
            this.gMapControl1.Zoom = 0D;
            // 
            // frmGestio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlText;
            this.ClientSize = new System.Drawing.Size(1410, 760);
            this.Controls.Add(this.gMapControl1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnNouRegistre);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnAlmacen);
            this.Controls.Add(this.btnUbi);
            this.Controls.Add(this.cmbAlmacen);
            this.Controls.Add(this.cmbTipusUbi);
            this.Controls.Add(this.txtSigla);
            this.Controls.Add(this.txtLatitud);
            this.Controls.Add(this.txtLongitud);
            this.Controls.Add(this.txtDirrecio);
            this.Controls.Add(this.txtDescUbi);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmGestio";
            this.Text = "Gestió D\'ubicació";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtDescUbi;
        private System.Windows.Forms.TextBox txtDirrecio;
        private System.Windows.Forms.TextBox txtLongitud;
        private System.Windows.Forms.TextBox txtLatitud;
        private System.Windows.Forms.TextBox txtSigla;
        private System.Windows.Forms.ComboBox cmbTipusUbi;
        private System.Windows.Forms.ComboBox cmbAlmacen;
        private System.Windows.Forms.Button btnUbi;
        private System.Windows.Forms.Button btnAlmacen;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnNouRegistre;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Data.Entity.Core.EntityClient.EntityCommand entityCommand1;
        private System.Data.Entity.Core.EntityClient.EntityCommand entityCommand2;
        private GMap.NET.WindowsForms.GMapControl gMapControl1;
    }
}

