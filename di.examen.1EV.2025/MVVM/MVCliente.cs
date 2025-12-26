using di.examen._1EV._2025.Backend.Modelos;
using di.examen._1EV._2025.Backend.Repositorios;
using di.examen._1EV._2025.MVVM;
using di.examen_1EV._2025.MVVM.Base;
using System.Windows;

namespace di.examen._1EV._2025.MVVM
{
    internal class MVCliente : MVBase
    {
        private readonly ClienteRepository _clienteRepository;
        private readonly EmpleadoRepository _empleadoRepository;


        public MVCliente(ClienteRepository clienteRepository, EmpleadoRepository empleadoRepository)
        {
            _clienteRepository = clienteRepository;
            _empleadoRepository = empleadoRepository;
        }

        private string _nombreCliente;
        public string NombreCliente
        {
            get => _nombreCliente;
            set => SetProperty(ref _nombreCliente, value);
        }
        private string _nombreContacto;
        public string NombreContacto
        {
            get => _nombreContacto;
            set => SetProperty(ref _nombreContacto, value);
        }
        private string _apellidoContacto;
        public string ApellidoContacto
        {
            get => _apellidoContacto;
            set => SetProperty(ref _apellidoContacto, value);
        }
        private string _telefono;
        public string Telefono
        {
            get => _telefono;
            set => SetProperty(ref _telefono, value);
        }
        private string _fax;
        public string Fax
        {
            get => _fax;
            set => SetProperty(ref _fax, value);
        }
        private string _lineaDireccion1;
        public string LineaDireccion1
        {
            get => _lineaDireccion1;
            set => SetProperty(ref _lineaDireccion1, value);
        }
        private string _lineaDireccion2;
        public string LineaDireccion2
        {
            get => _lineaDireccion2;
            set => SetProperty(ref _lineaDireccion2, value);
        }
        private string _ciudad;
        public string Ciudad
        {
            get => _ciudad;
            set => SetProperty(ref _ciudad, value);
        }
        private string _region;
        public string Region
        {
            get => _region;
            set => SetProperty(ref _region, value);
        }
        private string _pais;
        public string Pais
        {
            get => _pais;
            set => SetProperty(ref _pais, value);
        }
        private string _codigoPostal;
        public string CodigoPostal
        {
            get => _codigoPostal;
            set => SetProperty(ref _codigoPostal, value);
        }
        private List<Empleado> _listaEmpleados;
        public List<Empleado> ListaEmpleados
        {
            get => _listaEmpleados;
            set => SetProperty(ref _listaEmpleados, value);
        }

        private List<Cliente> _listaClientes;
        public List<Cliente> ListaClientes
        {
            get => _listaClientes;
            set => SetProperty(ref _listaClientes, value);
        }
        private decimal _limiteCredito;
        public decimal LimiteCredito
        {
            get => _limiteCredito;
            set => SetProperty(ref _limiteCredito, value);
        }

        private int _codigoEmpleadoRepVentas;
        public int CodigoEmpleadoRepVentas
        {
            get => _codigoEmpleadoRepVentas;
            set => SetProperty(ref _codigoEmpleadoRepVentas, value);
        }


        public void LimpiarCampos()
        {
            NombreCliente = "";
            NombreContacto = "";
            ApellidoContacto = "";
            Telefono = "";
            Fax = "";
            LineaDireccion1 = "";
            LineaDireccion2 = "";
            Ciudad = "";
            Region = "";
            Pais = "";
            CodigoPostal = "";
            LimiteCredito = 0;
            CodigoEmpleadoRepVentas = 0;
        }
        public async Task Inicializa()
        {
            ListaClientes = await _clienteRepository.GetAllAsync();
            ListaEmpleados = await _empleadoRepository.GetAllAsync();
            LimpiarCampos();
        }

        public async Task<bool> GuardarAsync()
        {
            try
            {
                bool esValido = await ValidarClienteAsync();
                if (!esValido) return false;

                int nuevoCodigo = await _clienteRepository.GetLastCodigoClienteAsync() + 1;
                Cliente nuevoCliente = new Cliente
                {
                    CodigoCliente = nuevoCodigo,
                    NombreCliente = NombreCliente,
                    NombreContacto = NombreContacto,
                    ApellidoContacto = ApellidoContacto,
                    Telefono = Telefono,
                    Fax = Fax,
                    LineaDireccion1 = LineaDireccion1,
                    LineaDireccion2 =LineaDireccion2,
                    Ciudad = Ciudad,
                    Region = Region,
                    Pais = Pais,
                    CodigoPostal = CodigoPostal,
                    CodigoEmpleadoRepVentas = CodigoEmpleadoRepVentas
                };
                await _clienteRepository.AddAsync(nuevoCliente);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> ValidarClienteAsync()
        {
            if (string.IsNullOrWhiteSpace(NombreCliente))
            {
                MessageBox.Show("Falta el nombre del cliente");
                return false;
            }

            if (NombreCliente.Length > 50)
            {
                MessageBox.Show("NombreCliente supera 50 caracteres");
                return false;
            }

            if (!string.IsNullOrEmpty(NombreContacto) && NombreContacto.Length > 30)
            {
                MessageBox.Show("NombreContacto supera 30 caracteres");
                return false;
            }

            if (ApellidoContacto.Length > 30)
            {
                MessageBox.Show("ApellidoContacto supera 30 caracteres");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Telefono))
            {
                MessageBox.Show("Falta el teléfono");
                return false;
            }

            if (Telefono.Length > 12)
            {
                MessageBox.Show("Telefono supera 12 caracteres");
                return false;
            }

            if (string.IsNullOrEmpty(Fax))
            {
                MessageBox.Show("Falta el fax");
                return false;
            }

            if (string.IsNullOrWhiteSpace(LineaDireccion1))
            {
                MessageBox.Show("Falta la dirección 1");
                return false;
            }

            if (LineaDireccion1.Length > 50)
            {
                MessageBox.Show("LineaDireccion1 supera 50 caracteres");
                return false;
            }

            if (!string.IsNullOrEmpty(LineaDireccion2) && LineaDireccion2.Length > 50)
            {
                MessageBox.Show("LineaDireccion2 supera 50 caracteres");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Ciudad))
            {
                MessageBox.Show("Falta la ciudad");
                return false;
            }

            if (Ciudad.Length > 50)
            {
                MessageBox.Show("Ciudad supera 50 caracteres");
                return false;
            }

            if (!string.IsNullOrEmpty(Region) && Region.Length > 50)
            {
                MessageBox.Show("Region supera 50 caracteres");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(Pais) && Pais.Length > 50)
            {
                MessageBox.Show("Pais supera 50 caracteres");
                return false;
            }

            if (!string.IsNullOrEmpty(CodigoPostal) && CodigoPostal.Length > 5)
            {
                MessageBox.Show("CodigoPostal supera 5 caracteres");
                return false;
            }

            if (CodigoEmpleadoRepVentas == 0)
            {
                MessageBox.Show("Debes seleccionar un representante de ventas");
                return false;
            }

            return true;
        }

        }
    
    }