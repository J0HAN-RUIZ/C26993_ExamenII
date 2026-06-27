using C26993_ExamenII.DA;
using C26993_ExamenII.Model;

namespace C26993_ExamenII.BL
{
    public class MembresiaBL
    {
        private MembresiaDA _da = new MembresiaDA();

        public List<Membresia> ObtenerTodas(string identificacion = "")
        {
            return _da.ObtenerTodas(identificacion);
        }

        public Membresia ObtenerPorId(int id)
        {
            return _da.ObtenerPorId(id);
        }

        public void Agregar(Membresia m)
        {
            m.Estado = 1;
            m.MontoTotal = CalcularMonto(m.PrecioBaseMensual, m.TipoDePlan);
            m.FechaDeVencimiento = CalcularFechaVencimiento(m.FechaDeInicio, m.TipoDePlan);
            _da.Agregar(m);
        }

        public void Editar(Membresia m)
        {
            m.MontoTotal = CalcularMonto(m.PrecioBaseMensual, m.TipoDePlan);
            m.FechaDeVencimiento = CalcularFechaVencimiento(m.FechaDeInicio, m.TipoDePlan);
            _da.Editar(m);
        }

        public List<Membresia> ObtenerActivas(string identificacion = "")
        {
            return _da.ObtenerActivas(identificacion);
        }

        public List<Membresia> ObtenerVencidas(string identificacion = "")
        {
            return _da.ObtenerVencidas(identificacion);
        }

        private decimal CalcularMonto(decimal precioBase, int tipoPlan)
        {
            if (tipoPlan == 1) return precioBase * 1;
            if (tipoPlan == 2) return precioBase * 3 * 0.90m;
            if (tipoPlan == 3) return precioBase * 12 * 0.80m;
            return precioBase;
        }

        private DateTime CalcularFechaVencimiento(DateTime fechaInicio, int tipoPlan)
        {
            if (tipoPlan == 1) return fechaInicio.AddMonths(1);
            if (tipoPlan == 2) return fechaInicio.AddMonths(3);
            if (tipoPlan == 3) return fechaInicio.AddMonths(12);
            return fechaInicio;
        }
    }
}