using di.examen._1EV._2025.Backend.Modelos;
using di.examen._1EV._2025.Backend.Repositorios;
using di.examen_1EV._2025.MVVM.Base;
using System.Net;

namespace di.examen._1EV._2025.MVVM
{
    internal class MVEmpleado : MVBase
    {
        private readonly EmpleadoRepository _empleadoRepository;
        private readonly OficinaRepository _oficinaRepository;

            public MVEmpleado(EmpleadoRepository empleadoRepository, OficinaRepository oficinaRepository)
            {
                _empleadoRepository = empleadoRepository;
                _oficinaRepository = oficinaRepository;
            }

        public async Task Inicializa()
        {   ListaOficinas = await _oficinaRepository.GetAllAsync();
            ListaJefes = await _empleadoRepository.GetAllAsync();
            LimpiarCampos();
        }
        public void LimpiarCampos()
        {
            Nombre = "";
            Apellido1 = "";
            Apellido2 = "";
            Extension = "";
            Email = "";
            Puesto = "";
            OficinaSeleccionada = null;
            JefeSeleccionado = null;
        }
        private string _nombre;
        public string Nombre
        {
            get => _nombre;
            set => SetProperty(ref _nombre, value);
        }

        private string _apellido1;
        public string Apellido1
        {
            get => _apellido1;
            set => SetProperty(ref _apellido1, value);
        }
        private string _apellido2;
        public string Apellido2
        {
            get => _apellido2;
            set => SetProperty(ref _apellido2, value);
        }
        private string _extension;
        public string Extension
        {
            get => _extension;
            set => SetProperty(ref _extension, value);
        }
        private string _email;
        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        private string _puesto;
        public string Puesto
        {
            get => _puesto;
            set => SetProperty(ref _puesto, value);
        }
        private List<Oficina> _listaOficinas;
        public List<Oficina> ListaOficinas
        {
            get => _listaOficinas;
            set => SetProperty(ref _listaOficinas, value);
        }
        private List<Empleado> _listaJefes;
        public List<Empleado> ListaJefes
        {
            get => _listaJefes;
            set => SetProperty(ref _listaJefes, value);
        }
        private Oficina _oficinaSeleccionada;
        public Oficina OficinaSeleccionada
        {
            get => _oficinaSeleccionada;
            set => SetProperty(ref _oficinaSeleccionada, value);
        }
        private Empleado _jefeSeleccionado;
        public Empleado JefeSeleccionado
        {
            get => _jefeSeleccionado;
            set => SetProperty(ref _jefeSeleccionado, value);
        }

        public async Task<bool> ValidarEmpleadoAsync()
        {
            if (string.IsNullOrWhiteSpace(Nombre)) return false;
            if (Nombre.Length > 50) return false;
            if (string.IsNullOrWhiteSpace(Apellido1)) return false;
            if (Apellido1.Length > 50) return false;
            if (!string.IsNullOrEmpty(Apellido2) && Apellido2.Length > 50) return false;
            if (string.IsNullOrWhiteSpace(Extension)) return false;
            if (Extension.Length > 10) return false;
            if (string.IsNullOrWhiteSpace(Email)) return false;
            if (Email.Length > 100) return false;
            if (!string.IsNullOrEmpty(Puesto) && Puesto.Length > 50) return false;
            if (await _empleadoRepository.ExtensionExistsAsync(Extension)) return false;
            if (OficinaSeleccionada == null) return false;
            return true;
        }
        public async Task<bool> GuardarAsync()
        {            
            try
            {
                bool esValido = await ValidarEmpleadoAsync();
                if (!esValido) return false;


                int nuevoCodigo = await _empleadoRepository.GetLastCodigoEmpleadoAsync() + 1;
                Empleado nuevoEmpleado = new Empleado
                {
                    CodigoEmpleado = nuevoCodigo,
                    Nombre = Nombre,
                    Apellido1 = Apellido1,
                    Apellido2 = Apellido2,
                    Extension = Extension,
                    Email = Email,
                    Puesto = Puesto,
                    CodigoOficina = OficinaSeleccionada.CodigoOficina,
                    CodigoJefe = JefeSeleccionado?.CodigoEmpleado
                };         
              
                await _empleadoRepository.AddAsync(nuevoEmpleado);
                LimpiarCampos();
                await _empleadoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
            
        }


    }
}
