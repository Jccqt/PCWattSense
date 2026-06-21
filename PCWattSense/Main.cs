using LibreHardwareMonitor.Hardware;

namespace PCWattSense
{
    public partial class Main : Form
    {
        private Computer computer;

        public Main()
        {
            InitializeComponent();
        }
        private void Main_Load(object sender, EventArgs e)
        {
            InitializeHardware();
            DisplayHardwareNames();
        }

        private void InitializeHardware()
        {
            computer = new Computer
            {
                IsCpuEnabled = true,
                IsGpuEnabled = true
            };

            computer.Open();
        }

        private void DisplayHardwareNames()
        {
            string cpuName = "CPU not detected";
            string gpuName = "GPU not detected";

            foreach (IHardware hardware in computer.Hardware)
            {
                // Check if the hardware is a CPU
                if (hardware.HardwareType == HardwareType.Cpu)
                {
                    cpuName = hardware.Name;
                }
                // Check if the hardware is a GPU (Nvidia, AMD, or Intel)
                else if (hardware.HardwareType == HardwareType.GpuNvidia ||
                         hardware.HardwareType == HardwareType.GpuAmd ||
                         hardware.HardwareType == HardwareType.GpuIntel)
                {
                    gpuName = hardware.Name;
                }
            }

            // Update the labels on your form
            lblCpuName.Text = cpuName;
            lblGpuName.Text = gpuName;
        }

        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            computer?.Close();
        }
    }
}
