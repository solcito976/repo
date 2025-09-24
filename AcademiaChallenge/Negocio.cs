using AcademiaChallenge.Exceptions;
using AcademiaChallenge.Model;

namespace AcademiaChallenge
{
    public class Negocio
    {
        private readonly List<Cliente> Clientes = [];
        private readonly List<Pedido> Pedidos = [];
        private readonly List<Recibo> Recibos = [];
        private readonly List<Factura> Facturas = [];

        #region private
        private void ValidarNuevoCliente(string codigoCliente, string razonSocialCliente, double porcentajeImpuestos)
        {
            Cliente? cliente = Clientes.FirstOrDefault();
            if (cliente != null &&
                cliente.CodigoCliente == codigoCliente &
                cliente.RazonSocialCliente == razonSocialCliente &
                cliente.PorcentajeImpuestos == porcentajeImpuestos)
            {
                throw new AgregarCienteDuplicadoException();
            }
        }

        private void ValidarFactura(int numeroPedido, int numeroRecibo, DateTime fecha)
        {
            if (Recibos.Single().Importe != Pedidos.Single().Renglones.Single().PrecioTotal + Pedidos.Single().Renglones.Single().PrecioTotal * Clientes.Single().PorcentajeImpuestos)
            {
                throw new NoCoincideimportePedidoyReciboException();
            }
        }
        #endregion

        #region public
        /// <summary>
        /// Agrega en el registro de clientes del negocio un cliente con los datos enviados por parámetro.
        /// </summary>
        /// <param name="codigoClienter"></param>
        /// <param name="razonSocialCliente"></param>
        /// <param name="porcentajeImpuestos"></param>
        public void AgregarCliente(string codigoCliente, string razonSocialCliente, double porcentajeImpuestos)
        {
            ValidarNuevoCliente(codigoCliente, razonSocialCliente, porcentajeImpuestos);
            Clientes.Add(
                new Cliente()
                {
                    CodigoCliente = codigoCliente,
                    RazonSocialCliente = razonSocialCliente,
                    PorcentajeImpuestos = porcentajeImpuestos
                }
            );
        }

        /// <summary>
        /// Carga un pedido con los datos enviados por parámetro
        /// </summary>
        /// <param name="numero"></param>
        /// <param name="fecha"></param>
        /// <param name="codigoCliente"></param>
        /// <param name="razonSocialCliente"></param>
        /// <param name="renglones"></param>
        public void AgregarPedido(int numero, DateTime fecha, string codigoCliente, string razonSocialCliente,
            List<(int numeroRenglon, string codigoArticulo, string descripcionArticulo, double cantidadPedida, double precioUnitario, double precioTotal)> renglones)
        {
            Pedidos.Add(new()
            {
                Numero = numero,
                Fecha = fecha,
                CodigoCliente = codigoCliente,
                RazonSocialCliente = razonSocialCliente,
                Renglones = [ new()
                {
                    Numero = renglones.Single().numeroRenglon,
                    CodigoArticulo = renglones.Single().codigoArticulo,
                    DescripcionArticuto = renglones.Single().descripcionArticulo,
                    CantidadPedida = renglones.Single().cantidadPedida,
                    PrecioUnitario = renglones.Single().precioUnitario,
                    PrecioTotal = renglones.Single().precioTotal
                } ]
            });
        }

        /// <summary>
        /// Carga un recibo con los datos enviados por parámetro
        /// </summary>
        /// <param name="numero"></param>
        /// <param name="fecha"></param>
        /// <param name="codigoCliente"></param>
        /// <param name="razonSocialCliente"></param>
        /// <param name="importe"></param>
        public void AgregarRecibo(int numero, DateTime fecha, string codigoCliente, string razonSocialCliente, double importe)
        {
            Recibos.Add(new()
            {
                Numero = numero,
                Fecha = fecha,
                CodigoCliente = codigoCliente,
                RazonSocialCliente = razonSocialCliente,
                Importe = importe
            });
        }

        /// <summary>
        /// Genera una factura en referencia al pedido y recibo enviados por parámetro
        /// </summary>
        /// <param name="numeroPedido"></param>
        /// <param name="numeroRecibo"></param>
        /// <param name="fecha"></param>
        /// <returns>número de la factura generada</returns>
        public int Facturar(int numeroPedido, int numeroRecibo, DateTime fecha)
        {
            ValidarFactura(numeroPedido, numeroRecibo, fecha);
            int numeroFactura = Facturas.Count + 1;
            Facturas.Add(new Factura()
            {
                Numero = numeroFactura,
                Fecha = fecha,
                CodigoCliente = Recibos.Single().CodigoCliente,
                RazonSocialCliente = Recibos.Single().RazonSocialCliente,
                Renglones = [ new()
                {
                    Numero = Pedidos.Single().Renglones.Single().Numero,
                    CodigoArticuto = Pedidos.Single().Renglones.Single().CodigoArticulo,
                    DescripcionArticuto = Pedidos.Single().Renglones.Single().DescripcionArticuto,
                    Cantidad = Pedidos.Single().Renglones.Single().CantidadPedida,
                    PrecioUnitario = Pedidos.Single().Renglones.Single().PrecioUnitario,
                    PrecioTotal = Pedidos.Single().Renglones.Single().PrecioTotal
                }],
                TotalSinImpuestos = Pedidos.Single().Renglones.Single().PrecioTotal,
                TotalImpuestos = Pedidos.Single().Renglones.Single().PrecioTotal * Clientes.Single().PorcentajeImpuestos,
                TotalConImpuestos = Recibos.Single().Importe
            });
            return numeroFactura;
        }

        public Factura ObtenerFactura(int numeroFactura)
        {
            return Facturas.Single();
        }
        #endregion
    }
}
