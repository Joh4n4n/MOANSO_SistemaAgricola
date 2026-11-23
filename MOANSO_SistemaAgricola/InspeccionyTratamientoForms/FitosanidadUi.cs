using System.Windows.Forms;

namespace MOANSO_SistemaAgricola
{
    /// <summary>Navegación de presentación; no consulta ni modifica datos de negocio.</summary>
    internal static class FitosanidadUi
    {
        internal static void AbrirPantalla(IWin32Window owner, Form formulario)
        {
            using (formulario)
            {
                formulario.ShowDialog(owner);
            }
        }
    }
}
