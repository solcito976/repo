using AcademiaChallenge;
using AcademiaChallenge.Exceptions;
using AcademiaChallenge.Model;

namespace AcademiaChallengeTest
{
    [TestClass]
    public class NegocioTest
    {
        #region valores para testear
        private const string codigoCliente1 = "codigoClienter1";
        private const string razonSocialCliente1 = "razonSocialCliente1";
        private const double porcentajeImpuestoCliente1 = 0.1;
        private const string codigoArticulo1 = "codigoArticulo1";
        private const string descripcionArticulo1 = "descripcionArticulo1";
        private const double cantidadPedida1 = 3;
        private const double precioUnitario1 = 5;
        private const double precioTotal1 = 15;
        private const double importeRecibo1 = 16.5;

        private readonly DateTime fecha1 = new(1);
        private readonly DateTime fecha2 = new(2);
        private readonly DateTime fecha3 = new(3);
        #endregion

        #region tests circuito
        [TestMethod]
        public void Facturar_UnCliente_UnPedido_UnArticulo()
        {
            Negocio negocio = new();
            negocio.AgregarCliente(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1);
            negocio.AgregarPedido(1, fecha1, codigoCliente1, razonSocialCliente1,
                [(1, codigoArticulo1, descripcionArticulo1, cantidadPedida1, precioUnitario1, precioTotal1)]);
            negocio.AgregarRecibo(1, fecha2, codigoCliente1, razonSocialCliente1, importeRecibo1);
            int numeroFactura = negocio.Facturar(1, 1, fecha3);
            Factura factura = negocio.ObtenerFactura(numeroFactura);
            Assert.AreEqual(1, numeroFactura);
            Assert.AreEqual(numeroFactura, factura.Numero);
            Assert.AreEqual(fecha3, factura.Fecha);
            Assert.AreEqual(codigoCliente1, factura.CodigoCliente);
            Assert.AreEqual(razonSocialCliente1, factura.RazonSocialCliente);
            Assert.AreEqual(1, factura.Renglones.Count);
            Assert.AreEqual(1, factura.Renglones.Single().Numero);
            Assert.AreEqual(codigoArticulo1, factura.Renglones.Single().CodigoArticuto);
            Assert.AreEqual(descripcionArticulo1, factura.Renglones.Single().DescripcionArticuto);
            Assert.AreEqual(cantidadPedida1, factura.Renglones.Single().Cantidad);
            Assert.AreEqual(precioUnitario1, factura.Renglones.Single().PrecioUnitario);
            Assert.AreEqual(precioTotal1, factura.Renglones.Single().PrecioTotal);
            Assert.AreEqual(precioTotal1, factura.TotalSinImpuestos);
            Assert.AreEqual(1.5, factura.TotalImpuestos);
            Assert.AreEqual(importeRecibo1, factura.TotalConImpuestos);
        }
        #endregion

        #region validaciones simples
        [TestMethod]
        public void AgregarDosVecesMismoClienteTiraErrorDuplicado()
        {
            Negocio negocio = new();
            negocio.AgregarCliente(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1);
            Assert.ThrowsException<AgregarCienteDuplicadoException>(() => negocio.AgregarCliente(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1));
        }
        #endregion

        #region validaciones de circuito
        [TestMethod]
        public void Facturar_UnCliente_UnPedido_UnArticulo_SiNoCoincidenImportesTiraError()
        {
            Negocio negocio = new();
            negocio.AgregarCliente(codigoCliente1, razonSocialCliente1, porcentajeImpuestoCliente1);
            negocio.AgregarPedido(1, fecha1, codigoCliente1, razonSocialCliente1,
                [(1, codigoArticulo1, descripcionArticulo1, cantidadPedida1, precioUnitario1, precioTotal1)]);
            negocio.AgregarRecibo(1, fecha2, codigoCliente1, razonSocialCliente1, precioTotal1);
            Assert.ThrowsException<NoCoincideimportePedidoyReciboException>(() => negocio.Facturar(1, 1, fecha3));
        }
        #endregion
    }
}