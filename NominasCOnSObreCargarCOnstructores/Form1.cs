namespace NominasCOnSObreCargarCOnstructores
{
    public partial class Form1 : Form
    {
        //Usamos la clase lista
        //pasamos la clase nomina como parametro 
        //creamos una objeto de lista llamado nominas y se realiza una instancia usando su constructor
        List<Nomina> nominas = new List<Nomina>();  
        public Form1()
        {
            InitializeComponent();
            //Lo mando llamar dentro del constructor del formulario para que lo inicialice
            ConfigurarData();
        }

        //Vamos a configurar el data

        public void ConfigurarData()
        {
            //para generar el numero de columnas necesarias
            dgvDatos.ColumnCount = 8;
            //para darle nombre a cada una de las columnas
            dgvDatos.Columns[0].Name = "Numero de empleado";
            dgvDatos.Columns[1].Name = "Nombre del empleado";
            dgvDatos.Columns[2].Name = "Departamento";
            dgvDatos.Columns[3].Name = "Horas Trabajadas";
            dgvDatos.Columns[4].Name = "Bono";
            dgvDatos.Columns[5].Name = "Sueldo Base";
            dgvDatos.Columns[6].Name = "ISR";
            dgvDatos.Columns[7].Name = "Sueldo Neto";
            //para que se autoajusten
            dgvDatos.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        }

        //Vamos a configurar el metodo que actualizara el DataGrid

        public void ActualizarData()
        { 
           dgvDatos.Rows.Clear();
            foreach (var nomina in nominas) //por cada elemento en la variable nomina
                                            //dentro de la lista de nominas
                                            //se traera los elementos que indicamos
                                            //que son las propiedades y metodos de  la clase
                                            //nomina
            {
                //agregamos por renglones cada propiedad y metodo en el data grid
                dgvDatos.Rows.Add(nomina.NumeroEmpleado,
                        nomina.Nombre,
                        nomina.Departamento,
                        nomina.HorasTrabajadas,
                        nomina.Bono,
                        nomina.CalcularSueldoBase(),
                        nomina.CalcularISR(),
                        nomina.CalcularSueldoNeto()
                    );
            }
        
        }


        private void button1_Click(object sender, EventArgs e)
        {
            int numeroEmpleado = int.Parse(txtNumeroEmpleado.Text);
            string nombre = txtNombreEmpleado.Text;
            string departamento = cbDepartamento.Text;
            int horasTrabajadas = int.Parse(txtHoraTrabajadas.Text);

            //Definimos un variable de tipo nomina.

            Nomina nominita;

            if (departamento == "Administrativo")
            {
                //Instanciamos y usamos el constructor que no recibe bono
                //el que desarrollamos para inicializar administrativos

                nominita = new Nomina(numeroEmpleado, nombre, departamento, horasTrabajadas);
            }
            else 
            { 
            
                //Tenemos que leer el bono que se le dara
                decimal bono = decimal.Parse(txtBono.Text);
                //Instanciamos y usamos el constructor que recibe bono
                //el que desarrollamos para inicializar vendedores

                nominita = new Nomina(numeroEmpleado,nombre,departamento,horasTrabajadas,bono);
            
            }


            nominas.Add(nominita);
            //aqui lo mandamos llamar para que cada registros se agregue al data
            ActualizarData();
            //Enviamos en un Message para indicar que se registro
            MessageBox.Show("Nomina calculada correctamente");

            //vamos a probar
            

            //Ahora tenemos que guardar esos objetos en una lista, para utilizar
           //el metodo add y agregarlos a la lista.

            //Ahora voy a crear los metodos para configurar el data y visualizar los datos sobre el datagrid

            //Funciona...
        }
    }
}
