using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;


namespace GeoWindow
{
    public partial class FrmGeocodificacio : Form
    {
        #region Properties
        private GMapOverlay markersOverlay;
        private GMarkerGoogle markerAdr;
        Bitmap iconoAlmacen;
        Bitmap iconoOK;
        Bitmap iconoMarker;
        Bitmap iconoArow;
        private bool isClic = false;
        public string Adr { get; private set; }
        public string Lat { get; private set; }
        public string Lon { get; private set; }
        #endregion
        public FrmGeocodificacio()
        {
            InitializeComponent();
            GMaps.Instance.Mode = AccessMode.ServerOnly;
            GMapProvider.UserAgent = "ProvaMaps/v1.0 (denis.tamayo.25@sarriasalesians.cat)";
        }
        #region Events
        private void FrmGeocodificacio_Load(object sender, EventArgs e)
        {
            pnlTop.BackColor = pnlBottom.BackColor = pnlLeft.BackColor = pnlRight.BackColor =
            btnAccept.BackColor = btnPunt.BackColor = btnArrow.BackColor = ColorTranslator.FromHtml("#7A66EC");
            iconoAlmacen = new Bitmap(new Bitmap(@"warehouse.png"), new Size(60, 60));
            iconoArow = new Bitmap(new Bitmap(@"arrow.png"), new Size(50, 50));
            iconoOK = new Bitmap(new Bitmap(@"ok.png"), new Size(50, 50));
            iconoMarker = new Bitmap(new Bitmap(@"marker.png"), new Size(50, 50));
            btnAccept.Image = iconoOK;
            btnAccept.Text = "  Acceptar";
            btnAccept.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAccept.ImageAlign = ContentAlignment.MiddleCenter;
            btnAccept.TextAlign = ContentAlignment.MiddleCenter;
            btnPunt.Image = iconoMarker;
            btnPunt.Padding = new Padding(8, 0, 8, 0);
            btnPunt.Text = "  Adreça a punt geogràfic";
            btnPunt.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPunt.ImageAlign = ContentAlignment.MiddleCenter;
            btnPunt.TextAlign = ContentAlignment.MiddleCenter;
            btnArrow.Image = iconoArow;
            InicialitzarMapa();
        }

        private void btnPunt_Click(object sender, EventArgs e)
        {
            ShowAdress();
        }

        private void btnMouse_Click(object sender, EventArgs e)
        {
            isClic = true;
        }
        private void gMap_MouseClick(object sender, MouseEventArgs e)
        {
            if (isClic)
            {
                PointLatLng point = this.gMap.FromLocalToLatLng(e.X, e.Y);
                AfegirMarcadors(point);
                isClic = false;
            }
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            SetDirection();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void lblX_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region Functions
        private void InicialitzarMapa()
        {
            gMap.DragButton = MouseButtons.Left;
            gMap.CanDragMap = true;
            gMap.MapProvider = GMapProviders.OpenStreetMap;
            gMap.SetPositionByKeywords("Escola Professional Salesiana de Sarrià, Catalunya");
            gMap.MinZoom = 2;
            gMap.MaxZoom = 18;
            gMap.Zoom = 13;
            gMap.AutoScroll = true;

            markersOverlay = new GMapOverlay("FitesDeRuta");
            gMap.Overlays.Add(markersOverlay);
        }

        private void AfegirMarcadors(PointLatLng punt)
        {
            if (markerAdr != null)
            {
                markersOverlay.Markers.Remove(markerAdr);
            }
            markerAdr = new GMarkerGoogle(punt, iconoAlmacen);

            markerAdr.ToolTipText = Inverse(punt);
            markerAdr.ToolTipMode = MarkerTooltipMode.OnMouseOver;
            markersOverlay.Markers.Add(markerAdr);
            txtLat.Text = ((float)punt.Lat).ToString();
            txtLon.Text = ((float)punt.Lng).ToString();
            txtAdr.Text = markerAdr.ToolTipText;
        }
        private string Inverse(PointLatLng punt)
        {
            string adrecaTrobada = "";
            GeoCoderStatusCode status;
            Placemark? placemark = GMapProviders.OpenStreetMap.GetPlacemark(punt, out status);

            if (status == GeoCoderStatusCode.OK && placemark.HasValue)
            {
                adrecaTrobada = placemark.Value.Address;
            }
            return adrecaTrobada;
        }
        private void ShowAdress()
        {
            if (txtAdr.Text != "")
            {

                gMap.GetPositionByKeywords(txtAdr.Text, out PointLatLng GMapPoint);
                float latA = (float)GMapPoint.Lat;

                float lonA = (float)GMapPoint.Lng;

                PointLatLng puntInteres = new PointLatLng(latA, lonA);
                txtLat.Text = latA.ToString();
                txtLon.Text = lonA.ToString();
                if (markerAdr != null)
                {
                    markersOverlay.Markers.Remove(markerAdr);
                }
                markerAdr = new GMarkerGoogle(puntInteres, iconoAlmacen);
                markerAdr.ToolTipText = txtAdr.Text;
                markerAdr.ToolTipMode = MarkerTooltipMode.OnMouseOver;
                markersOverlay.Markers.Add(markerAdr);
                gMap.SetPositionByKeywords(txtAdr.Text);
            }
            else
            {
                MessageBox.Show("Cal omplir una direcció.");
            }
        }
        private void SetDirection()
        {
            Lat = txtLat.Text;
            Lon = txtLon.Text;
            Adr = txtAdr.Text;
        }
        #endregion
    }
}
