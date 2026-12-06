using System.Drawing;

namespace VentasSiul.Escritorio.Helpers
{
    public static class ThemeColors
    {
        // Colores de fondo
        public static readonly Color FondoPrincipal = Color.FromArgb(30, 30, 35);
        public static readonly Color FondoPanel = Color.FromArgb(45, 45, 50);
        public static readonly Color FondoInput = Color.FromArgb(35, 35, 40);
        public static readonly Color FondoGrid = Color.FromArgb(40, 40, 45);
        public static readonly Color FondoGridHeader = Color.FromArgb(52, 73, 94);

        // Colores de texto
        public static readonly Color TextoPrincipal = Color.White;
        public static readonly Color TextoSecundario = Color.FromArgb(150, 150, 150);
        public static readonly Color TextoInput = Color.White;
        public static readonly Color TextoGrid = Color.White;

        // Colores de borde
        public static readonly Color BordeInput = Color.FromArgb(60, 60, 65);
        public static readonly Color BordePanel = Color.FromArgb(50, 50, 55);

        // Colores de botones
        public static readonly Color BotonPrimario = Color.FromArgb(52, 152, 219);
        public static readonly Color BotonExito = Color.FromArgb(46, 204, 113);
        public static readonly Color BotonPeligro = Color.FromArgb(231, 76, 60);
        public static readonly Color BotonAdvertencia = Color.FromArgb(241, 196, 15);
        public static readonly Color BotonSecundario = Color.FromArgb(149, 165, 166);
        public static readonly Color BotonNeutro = Color.FromArgb(52, 73, 94);

        // Colores de acento
        public static readonly Color Acento = Color.FromArgb(52, 152, 219);
        public static readonly Color AcentoClaro = Color.FromArgb(41, 128, 185);
        public static readonly Color AcentoOscuro = Color.FromArgb(30, 60, 80);

        // Colores de éxito/peligro
        public static readonly Color Exito = Color.FromArgb(46, 204, 113);
        public static readonly Color Peligro = Color.FromArgb(231, 76, 60);
        public static readonly Color Advertencia = Color.FromArgb(241, 196, 15);
        public static readonly Color Informacion = Color.FromArgb(52, 152, 219);
    }
}