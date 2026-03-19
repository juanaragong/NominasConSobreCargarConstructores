using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NominasCOnSObreCargarCOnstructores
{
    internal class Nomina
    {
        //Agregamos las propiedades correspondientes

        public int NumeroEmpleado { get; set; }
        public  string Nombre { get; set; }
        public string Departamento { get; set; }
        public  int HorasTrabajadas { get; set; }
        public decimal PagoHora { get; set; }
        public decimal Bono { get; set; }

        //Creamos nuestro primer constructor
        //Recuerda que estos permiten inicializar los valores de un objeto.
        //Sus caracteristicas son que no regresan un valor, ni siquiera void
        //siempre son public y se llaman igual que la clase
        //y podemos tener sobrecarga de ellos.
        
        //Constructor por default...
        public Nomina()
        { 
        
        }

        //Ahora vamos a sobrecargarlo para poder inicializar el sueldo del empleado administrativo

        public Nomina(int numeroEmpleado, string nombre, string departamento, int horasTrabajadas)
        { 
            //Propiedad de la clase = valor que se recibe como parametro
             NumeroEmpleado=numeroEmpleado;
             Nombre=nombre;
             Departamento=departamento;
             HorasTrabajadas=horasTrabajadas;
            //EL sueldo por hora no lo recibimos por que este constructor lo utilizare para inicializar empleados
            //administrativos por lo cual su sueldo por hora siempre es de 90 pesos
            PagoHora = 90.00m;
    
        }

        //Ahora vamos nuevamente a sobrecargarlo para poder inicializar el sueldo del empleado 
        //de ventas, ademas de aqui necesitaremos recibir el bono que se le otorga.

        public Nomina(int numeroEmpleado, string nombre, string departamento, int horasTrabajadas, decimal bono) // Se tiene un parametro mas  que es el bono
        { 
            NumeroEmpleado=numeroEmpleado;
            Nombre=nombre;
            Departamento=departamento;
            HorasTrabajadas =horasTrabajadas;
            PagoHora = 190.00m;
            Bono = bono;
        }

        //Ya tenemos una sobrecarga del constructor uno por default, uno que inicializa la nomina
        //de un empleado administrativo con sueldo de 90 pesos, 
        //otro constructor que inicializa la el sueldo por hora de 190 pesos de un empleado de nominas
        //y ademas recibe como parametro un bono extra...

        //Ahora vamos a crear los metodos necesarios


        //1.- Vamos a calcular el sueldo base

        public decimal CalcularSueldoBase()
        {
            //Recordar que si es del departamento de ventas se le suma un bono

            if (Departamento == "Ventas")
                return (HorasTrabajadas * PagoHora) + Bono;
            else
                return HorasTrabajadas * PagoHora;
        
        }

        public decimal CalcularISR()
        {
            return CalcularSueldoBase() * .10m;
        }

        public decimal CalcularSueldoNeto()
        {
            return CalcularSueldoBase() - CalcularISR();
            
        }

    }
}
