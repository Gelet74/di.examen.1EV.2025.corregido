using di.examen._1EV._2025.Backend.Modelos;
using di.examen._1EV._2025.Backend.Repositorios;
using di.examen_1EV._2025.MVVM.Base;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace di.examen._1EV._2025.MVVM
{
    internal class MVOficina : MVBase
    {
        private readonly OficinaRepository _oficinaRepository;

        public MVOficina(OficinaRepository oficinaRepository)
        {
            _oficinaRepository = oficinaRepository;
        }

        public async Task Inicializa()
        {
            LimpiarCampos();
        }

        private string _ciudad;
        public string Ciudad
        {
            get => _ciudad;
            set => SetProperty(ref _ciudad, value);
        }
        private string _pais;
        public string Pais
        {
            get => _pais;
            set => SetProperty(ref _pais, value);
        }
        private string _region;
        public string Region
        {
            get => _region;
            set => SetProperty(ref _region, value);
        }
        private string _codigoPostal;
        public string CodigoPostal
        {
            get => _codigoPostal;
            set => SetProperty(ref _codigoPostal, value);
        }
        private string _telefono;
        public string Telefono
        {
            get => _telefono;
            set => SetProperty(ref _telefono, value);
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
        private string _codigoOficina;
        public string CodigoOficina
        {
            get => _codigoOficina;
            set => SetProperty(ref _codigoOficina, value);
        }
        public void LimpiarCampos()
        {
            CodigoOficina = "";
            Ciudad = "";
            Pais = "";
            Region = "";
            CodigoPostal = "";
            Telefono = "";
            LineaDireccion1 = "";
            LineaDireccion2 = "";
        }

        public async Task<bool> ValidarOficinaAsync()
        {
            if (string.IsNullOrWhiteSpace(CodigoOficina)) return false;
            if (!CodigoOficinaEsValido(CodigoOficina)) return false;
            if (!await CodigoOficinaEsUnicoAsync(CodigoOficina)) return false;
            if (string.IsNullOrWhiteSpace(Ciudad)) return false;
            if (Ciudad.Length > 30) return false;
            if (string.IsNullOrWhiteSpace(Pais)) return false;
            if (Pais.Length > 50) return false;
            if (!string.IsNullOrEmpty(Region) && Region.Length > 30) return false;
            if (!CodigoPostalEsValido(CodigoPostal)) return false;
            if (string.IsNullOrWhiteSpace(Telefono)) return false;
            if (string.IsNullOrWhiteSpace(LineaDireccion1)) return false;
            if (LineaDireccion1.Length > 50) return false;
            if (!string.IsNullOrEmpty(LineaDireccion2) && LineaDireccion2.Length > 50) return false;

            return true;
        }

        private bool CodigoPostalEsValido(string cp)
        {
            if (string.IsNullOrWhiteSpace(cp)) return false;
            if (cp.Length != 5) return false;
            return cp.All(char.IsDigit);
        }

        private bool CodigoOficinaEsValido(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo)) return false;
            if (codigo.Length != 7) return false;
            if (codigo[3] != '-') return false;

            string parte1 = codigo.Substring(0, 3);
            string parte2 = codigo.Substring(4, 3);

            return parte1.All(char.IsLetter) &&
                   parte2.All(char.IsLetter) &&
                   parte1.All(char.IsUpper) &&
                   parte2.All(char.IsUpper);
        }
        private async Task<bool> CodigoOficinaEsUnicoAsync(string codigo)
        {
            var existente = await _oficinaRepository.GetByCodigoAsync(codigo);
            return existente == null;
        }

        public async Task<bool> GuardarAsync()
        {
            try
            {
                bool esValido = await ValidarOficinaAsync();
                if (!esValido) return false;


                Oficina nuevaOficina = new Oficina
                {
                    CodigoOficina = CodigoOficina,
                    Ciudad = Ciudad,
                    Pais = Pais,
                    Region = Region,
                    CodigoPostal = CodigoPostal,
                    Telefono = Telefono,
                    LineaDireccion1 = LineaDireccion1,
                    LineaDireccion2 = LineaDireccion2
                };

                await _oficinaRepository.AddAsync(nuevaOficina);
                LimpiarCampos();
                await _oficinaRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }

        }

    }
}