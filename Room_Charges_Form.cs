using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Marcus_Febles_and_Yavier_Cruz
{
    public partial class Room_Charges_Form : Form
    {
        public Room_Charges_Form()
        {
            InitializeComponent();
        }

        private void Output(double total_room_charges, double additional_charges, double subtotal, double tax, double total_charges)
        {
            labelTotalRoomCharges.Text = total_room_charges.ToString();
            labelAdditionalCharges.Text = additional_charges.ToString();
            labelSubtotal.Text = subtotal.ToString();
            labelTax.Text = tax.ToString();
            labelTotalCharges.Text = total_charges.ToString();
        }
        private void Clear()
        {
            txtboxNights.Clear();
            txtboxNightlyCharges.Clear();
            txtboxRoomService.Clear();
            txtboxTelephone.Clear();
            txtboxMisc.Clear();
            maskedtxtboxClientId.Clear();
            txtboxNights.Focus(); // Devuelve el cursor al primer campo
        }


        private void button1_Click(object sender, EventArgs e)
        {
           try
            {
            //Calculation of all the charges
            int nights = int.TryParse(txtboxNights.Text, out var n) ? n : 0;
            int nightly_charges = int.TryParse(txtboxNightlyCharges.Text, out var nc) ? nc : 0;
            int room_service = int.TryParse(txtboxRoomService.Text, out var rs) ? rs : 0;
            int telephone = int.TryParse(txtboxTelephone.Text, out var tel) ? tel : 0;
            int misc = int.TryParse(txtboxMisc.Text, out var m) ? m : 0;

            // Do the math
            double total_room_charges = nights * nightly_charges;
            double additional_charges = room_service + telephone + misc;
            double subtotal = total_room_charges + additional_charges;
            double tax = subtotal * 0.115; // 11.5% tax
            double total_charges = subtotal + tax;

            // Display results in labels
            labelTotalRoomCharges.Text = total_room_charges.ToString("n2");
            labelAdditionalCharges.Text = additional_charges.ToString("n2");
            labelSubtotal.Text = subtotal.ToString("n2");
            labelTax.Text = tax.ToString("n2");
            labelTotalCharges.Text = total_charges.ToString("n2");


                var ans = MessageBox.Show( "¿Desea guardar esta transacción?","Guardar transacción", MessageBoxButtons.YesNo,MessageBoxIcon.Question );

                if (ans == DialogResult.Yes)
                {
                    
                    SaveTransaction(total_room_charges, additional_charges, subtotal, tax, total_charges);
                }

                Output(total_room_charges, additional_charges, subtotal, tax, total_charges);
            }
            catch
            {
                MessageBox.Show("Datos inválidos. Verifique los campos numéricos.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


            txtboxNights.Focus();

        }

        private void SaveTransaction(double total_room_charges, double additional_charges, double subtotal, double tax, double total_charges)
        {
            string directoryPath = Path.Combine(@"C:\record\");

          
            string filePath = Path.Combine(directoryPath, "RoomChargesFile.txt");

            try
            {
                
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                    MessageBox.Show("La carpeta 'record' fue creada exitosamente.",
                                    "Directorio creado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                
                if (!File.Exists(filePath))
                {
                    using (StreamWriter sw = File.CreateText(filePath))
                    {
                        sw.WriteLine("Fecha,Hora,ClientID,RoomCharges,AdditionalCharges,SubTotal,Tax,TotalRoomCharges");
                    }

                    MessageBox.Show("El archivo 'RoomChargesFile.txt' fue creado exitosamente.",
                                    "Archivo creado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("El archivo ya existe, todo está listo para guardar transacciones.",
                                    "Verificación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear la carpeta o el archivo: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            string clientId = maskedtxtboxClientId.Text.Trim();
            string fecha = DateTime.Now.ToString("yyyy-MM-dd");
            string hora = DateTime.Now.ToString("HH:mm:ss");

            string preview = string.Join(", ",
            fecha, hora, clientId,
            total_room_charges.ToString("F2", CultureInfo.InvariantCulture),
            additional_charges.ToString("F2", CultureInfo.InvariantCulture),
            subtotal.ToString("F2", CultureInfo.InvariantCulture),
            tax.ToString("F2", CultureInfo.InvariantCulture),
            total_charges.ToString("F2", CultureInfo.InvariantCulture)
        );

            if (FindIt(filePath, clientId, fecha, hora))
            {
                MessageBox.Show("Duplicado detectado (mismo ClientID, fecha y hora). NO se guardó.\n\nArchivo:\n" + filePath,
                                "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string csvLine = string.Join(",",
           fecha,
           hora,
           clientId,
           total_room_charges.ToString("F2", CultureInfo.InvariantCulture),
           additional_charges.ToString("F2", CultureInfo.InvariantCulture),
           subtotal.ToString("F2", CultureInfo.InvariantCulture),
           tax.ToString("F2", CultureInfo.InvariantCulture),
           total_charges.ToString("F2", CultureInfo.InvariantCulture)
       );

            File.AppendAllText(filePath, csvLine + Environment.NewLine);

            MessageBox.Show("Transacción guardada.\n\nArchivo:\n" + filePath + "\n\nLínea guardada:\n" + preview,
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool FindIt(string filePath, string clientId, string fecha, string hora)
        {
           
            if (!File.Exists(filePath))
                return false;

            try
            {
               
                foreach (var line in File.ReadLines(filePath).Skip(1))
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    
                    var parts = line.Split(',');
                    if (parts.Length < 8)
                        continue;

                    string f = parts[0].Trim(); 
                    string h = parts[1].Trim(); 
                    string cid = parts[2].Trim(); 

                   
                    if (cid.Equals(clientId, StringComparison.OrdinalIgnoreCase)
                        && f == fecha
                        && h == hora)
                    {
                        return true; 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al revisar duplicados: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();

            labelTotalRoomCharges.Text = string.Empty;
            labelAdditionalCharges.Text = string.Empty;
            labelSubtotal.Text = string.Empty;
            labelTax.Text = string.Empty;
            labelTotalCharges.Text = string.Empty;

           
            }

        private void labelFecha_Click(object sender, EventArgs e)
        {
           
        }

        private void Room_Charges_Form_Load(object sender, EventArgs e)
        {
            string Fecha = DateTime.Now.ToString("dd/MM/yyyy");

            labelFecha.Text = Fecha;

            string Hora = DateTime.Now.ToShortTimeString().ToString();

            labelTime.Text = Hora;
        }


        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (!maskedtxtboxClientId.MaskFull)
            {
                MessageBox.Show("Por favor, introduzca un Client ID válido (Ej: KC-7455).");
                return;
            }

            string clientID = maskedtxtboxClientId.Text;
            MessageBox.Show("Client ID ingresado: " + clientID);
        }

        private void mnuFileSave_Click(object sender, EventArgs e)
        {
            var ans = MessageBox.Show("¿Desea guardar esta transacción?", "Guardar transacción", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ans == DialogResult.Yes)
            {
                int nights = int.TryParse(txtboxNights.Text, out var n) ? n : 0;
                int nightly_charges = int.TryParse(txtboxNightlyCharges.Text, out var nc) ? nc : 0;
                int room_service = int.TryParse(txtboxRoomService.Text, out var rs) ? rs : 0;
                int telephone = int.TryParse(txtboxTelephone.Text, out var tel) ? tel : 0;
                int misc = int.TryParse(txtboxMisc.Text, out var m) ? m : 0;

                double total_room_charges = nights * nightly_charges;
                double additional_charges = room_service + telephone + misc;
                double subtotal = total_room_charges + additional_charges;
                double tax = subtotal * 0.115;
                double total_charges = subtotal + tax;


                Output(total_room_charges, additional_charges, subtotal, tax, total_charges);
                SaveTransaction(total_room_charges, additional_charges, subtotal, tax, total_charges);
            }

            
        }

        private void mnuFileOpen_Click(object sender, EventArgs e)
        {
            string initialDir = @"C:\record\";
            string defaultFile = "RoomChargesFile.txt";

            if (!Directory.Exists(initialDir))
            {
                MessageBox.Show("El directorio C:\\record\\ no existe.",
                                "Directorio no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = initialDir;
            ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            ofd.FileName = defaultFile;
            ofd.Title = "Seleccione el archivo RoomChargesFile.txt";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = ofd.FileName,
                        UseShellExecute = true
                    });

                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo abrir el archivo en Excel.\n" + ex.Message,
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
